using BlazorBlocks.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Blocks.Markdown.Tests;

public sealed class MarkdownBlockContractTests : BlockContractTests<MarkdownBlockModel>
{
    protected override void Register(IServiceCollection services) => services.AddBlazorBlocks().AddMarkdownBlock();

    protected override MarkdownBlockModel Filled() => new() { Markdown = "# Hi\n\nSome *text*" };
}
