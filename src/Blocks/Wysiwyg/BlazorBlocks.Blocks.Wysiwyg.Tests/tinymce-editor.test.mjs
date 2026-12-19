// Tests for how the rich text block sends its content to .NET. Run with: node --test "src/**/*.test.mjs"
import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import { beforeEach, mock, test } from 'node:test';

const source = await readFile(new URL('../BlazorBlocks.Blocks.Wysiwyg/wwwroot/tinymce-editor.js', import.meta.url), 'utf8');
const { split, createSender } = await import('data:text/javascript,' + encodeURIComponent(source));

mock.timers.enable({ apis: ['setTimeout'] });

let content, alive, sent, answer, sender;

beforeEach(() => {
    mock.timers.reset();
    mock.timers.enable({ apis: ['setTimeout'] });
    content = 'old';
    alive = true;
    sent = [];
    answer = () => true;
    sender = createSender((part, index, count) => {
        sent.push({ part, index, count });
        return answer();
    }, () => content, () => alive);
});

const settle = () => new Promise(resolve => setImmediate(resolve));

test('split keeps everything, in parts that fit in a message', () => {
    for (const html of ['', 'short', 'x'.repeat(8000), 'x'.repeat(8001), 'あ'.repeat(20000), 'x' + '😀'.repeat(10000)]) {
        const parts = split(html);
        assert.equal(parts.join(''), html);
        assert.ok(parts.length >= 1);
        for (const part of parts) {
            assert.ok(Buffer.byteLength(part) < 32 * 1024);
            assert.ok(part.isWellFormed?.() ?? true, 'an emoji was cut in half');
        }
    }
});

test('unchanged content is not sent', async () => {
    await sender.push();
    assert.equal(sent.length, 0);
});

test('all parts are sent at once and in order, without waiting for answers', () => {
    answer = () => new Promise(() => { });
    content = 'x'.repeat(20000);
    sender.push();
    assert.deepEqual(sent.map(s => [s.index, s.count]), [[0, 3], [1, 3], [2, 3]]);
});

test('typing is sent after a pause, once', () => {
    for (const text of ['a', 'ab', 'abc']) {
        content = text;
        sender.pushSoon();
        mock.timers.tick(100);
    }
    assert.equal(sent.length, 0);
    mock.timers.tick(250);
    assert.deepEqual(sent.map(s => s.part), ['abc']);
});

test('a click sends what was typed right before it', () => {
    content = 'new';
    sender.pushSoon();
    sender.pushUnconfirmed();
    assert.deepEqual(sent.map(s => s.part), ['new']);
});

test('content that is not confirmed is sent again', () => {
    answer = () => new Promise(() => { }); // The connection is down.
    content = 'new';
    sender.push();
    mock.timers.tick(4999);
    assert.equal(sent.length, 1);
    mock.timers.tick(1);
    assert.deepEqual(sent.map(s => s.part), ['new', 'new']);
});

test('content is sent again when .NET misses parts', async () => {
    answer = () => false;
    content = 'new';
    sender.push();
    await settle();
    answer = () => true;
    mock.timers.tick(5000);
    assert.equal(sent.length, 2);
});

test('confirmed content is not sent again', async () => {
    content = 'new';
    sender.push();
    await settle();
    mock.timers.tick(60000);
    sender.pushUnconfirmed();
    await sender.push();
    assert.equal(sent.length, 1);
});

test('what is typed while waiting for an answer is sent afterwards', async () => {
    let confirm;
    answer = () => new Promise(resolve => confirm = resolve);
    content = 'one';
    sender.push();
    content = 'two';
    sender.pushSoon();
    mock.timers.tick(250);
    assert.equal(sent.length, 1);
    confirm(true);
    await settle();
    assert.deepEqual(sent.map(s => s.part), ['one', 'two']);
});

test('nothing is sent after the block is removed or the sender is stopped', () => {
    content = 'new';
    sender.pushSoon();
    sender.stop();
    mock.timers.tick(60000);
    assert.equal(sent.length, 0);

    alive = false;
    sender.push();
    assert.equal(sent.length, 0);
});
