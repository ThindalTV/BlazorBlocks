using BlazorBlocks.Internals;
using BlazorBlocks.Internals.Configuration;

namespace BlazorBlocks.Tests.Model;

public class GroupPreviewTests
{
    private static GroupRegistration Group(params int[] widths) =>
        new("test", "Test", "bb-layout-grid", [.. widths.Select(w => new GroupColumn(w))]);

    [Fact]
    public void GetRows_SingleRow() => Assert.Equal([[4, 8]], GroupPreview.GetRows(Group(4, 8)));

    [Fact]
    public void GetRows_WrapsWhenWidthsExceedTwelve() =>
        Assert.Equal([[4, 8], [12]], GroupPreview.GetRows(Group(4, 8, 12)));

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Width_MustBeFromOneToTwelve(int width) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new GroupColumn(width));
}
