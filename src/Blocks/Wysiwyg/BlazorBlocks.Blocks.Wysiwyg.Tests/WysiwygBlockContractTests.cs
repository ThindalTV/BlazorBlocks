using BlazorBlocks.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Blocks.Wysiwyg.Tests;

public sealed class WysiwygBlockContractTests : BlockContractTests<WysiwygBlockModel>
{
    protected override void Register(IServiceCollection services) => services.AddBlazorBlocks().AddWysiwygBlock();

    protected override WysiwygBlockModel Filled() => new() { Content = "<p>Some <strong>text</strong></p>" };

    /// <summary>TinyMCE is the only field. It is created by JavaScript, see WysiwygBlockEditorTests.</summary>
    protected override bool HasFormFields => false;
}
