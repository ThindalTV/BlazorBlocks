namespace BlazorBlocks.Models;

/// <summary>What groups, columns and blocks on a page have in common.</summary>
public abstract class BaseModel
{
    private protected BaseModel()
    {
    }

    internal Guid Id { get; } = Guid.NewGuid();

    internal bool Collapsed { get; set; }
}
