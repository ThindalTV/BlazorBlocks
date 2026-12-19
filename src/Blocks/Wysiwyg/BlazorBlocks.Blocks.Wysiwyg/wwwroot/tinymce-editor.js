let loading = null;

function loadTinyMce(scriptUrl) {
    if (window.tinymce) {
        return Promise.resolve(window.tinymce);
    }

    loading ??= new Promise((resolve, reject) => {
        const script = document.createElement('script');
        script.src = scriptUrl;
        script.referrerPolicy = 'origin';
        script.onload = () => resolve(window.tinymce);
        script.onerror = () => {
            loading = null;
            reject(new Error(`Could not load TinyMCE from ${scriptUrl}`));
        };
        document.head.appendChild(script);
    });

    return loading;
}

// Text of this length is at most 24 KB as UTF-8, so a part fits in SignalR's default limit of 32 KB for a message.
const PART_LENGTH = 8000;
const FIRST_RETRY_MS = 5000;

export function split(html) {
    const parts = [];
    for (let start = 0; start < html.length || parts.length === 0;) {
        let end = start + PART_LENGTH;
        // Half a surrogate pair (an emoji, for example) can't be sent.
        if (end < html.length && /[\uD800-\uDBFF]/.test(html[end - 1])) {
            end--;
        }
        parts.push(html.slice(start, end));
        start = end;
    }
    return parts;
}

/**
 * Sends the content to .NET and makes sure that the last change gets there.
 *
 * All parts are sent at once, without waiting for answers. That way they arrive in order, and before anything the user does
 * next, such as choosing "Save". A stream would be read by the server at its own pace, after the click has been handled.
 *
 * What is sent while the connection is down is lost without an error, so content that isn't confirmed is sent again.
 */
export function createSender(send, getContent, isAlive) {
    let confirmed = getContent();
    let latest = 0;
    let waiting = false;
    let changed = false;
    let retryMs = FIRST_RETRY_MS;
    let typingTimer;
    let retryTimer;

    async function push() {
        clearTimeout(typingTimer);
        clearTimeout(retryTimer);
        changed = false;

        // Removed by Blazor. After a lost connection, the reference could even belong to another block by now.
        if (!isAlive()) {
            return;
        }

        const html = getContent();
        if (html === confirmed && !waiting) {
            return;
        }

        const id = ++latest;
        waiting = true;
        retryTimer = setTimeout(push, retryMs);
        retryMs = Math.min(retryMs * 2, 60000);

        let received;
        try {
            const parts = split(html);
            const results = await Promise.all(parts.map((part, index) => send(part, index, parts.length)));
            received = results[results.length - 1];
        } catch (e) {
            // .NET got it, but the app's own code failed. Sending it again would only repeat that.
            received = true;
            if (isAlive()) {
                console.error(e);
            }
        }

        // Otherwise newer content is on its way, or the retry takes care of it.
        if (id === latest && received) {
            clearTimeout(retryTimer);
            retryMs = FIRST_RETRY_MS;
            waiting = false;
            confirmed = html;
            if (changed) {
                push();
            }
        }
    }

    return {
        push,
        // Waits for a pause in the typing, and for the previous content to arrive so that a slow connection isn't flooded.
        pushSoon() {
            changed = true;
            clearTimeout(typingTimer);
            typingTimer = setTimeout(() => waiting || push(), 250);
        },
        pushUnconfirmed() {
            if (changed || waiting) {
                push();
            }
        },
        stop() {
            clearTimeout(typingTimer);
            clearTimeout(retryTimer);
        }
    };
}

// TinyMCE adds sibling nodes next to its target, which Blazor's diffing would not expect inside
// a component-rendered element, so the textarea is created here, inside an element Blazor leaves empty.
export async function create(host, dotNetRef, html, options) {
    const tinymce = await loadTinyMce(options.scriptUrl);
    if (!host.isConnected) {
        return { dispose() { } }; // The block was removed while the script was loading.
    }

    const textarea = document.createElement('textarea');
    textarea.value = html ?? '';
    host.appendChild(textarea);

    // In an expanded (near-fullscreen) dialog the editor fills the window instead of using the fixed height.
    // The offset leaves room for the dialog margin, its header and padding.
    const expanded = host.closest('.bb-dialog--expanded') !== null;
    if (expanded) {
        host.style.height = 'calc(100vh - 11.5rem)';
    }

    const [editor] = await tinymce.init({
        target: textarea,
        license_key: options.licenseKey,
        height: expanded ? '100%' : options.height,
        // A modal <dialog> makes everything outside it inert, so menus and dialogs must not mount under document.body.
        ui_container: host.closest('dialog') ?? undefined,
        menubar: false,
        branding: false,
        promotion: false,
        // Images without a real address would be saved but not published, because the sanitizer removes data: and blob:
        // addresses. So they are not accepted, neither as files nor as part of content copied from elsewhere.
        paste_data_images: false,
        paste_postprocess: (_, args) =>
            args.node.querySelectorAll('img[src^="data:" i], img[src^="blob:" i]').forEach(img => img.remove()),
        plugins: 'lists link image table code autolink',
        toolbar: 'undo redo | blocks | bold italic underline strikethrough | forecolor backcolor | ' +
            'alignleft aligncenter alignright | bullist numlist outdent indent | link image table | removeformat code'
    });

    const sender = createSender(
        (part, index, count) => dotNetRef.invokeMethodAsync('OnContentChanged', part, index, count),
        () => editor.getContent(),
        () => host.isConnected);

    editor.on('input change undo redo', sender.pushSoon);
    editor.on('blur', sender.push);
    // Before Blazor hears about the click, whatever it is on. Covers changes that were lost with the connection.
    window.addEventListener('click', sender.pushUnconfirmed, true);

    return {
        dispose() {
            sender.stop();
            window.removeEventListener('click', sender.pushUnconfirmed, true);
            editor.remove();
            textarea.remove();
        }
    };
}
