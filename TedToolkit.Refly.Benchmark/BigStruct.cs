namespace TedToolkit.Refly.Benchmark;

/// <summary>
/// A mutable disposable value used by both benchmark cases.
/// </summary>
public struct BigStruct : IDisposable
{
    /// <summary>
    /// The current value.
    /// </summary>
    public int Value;

    /// <inheritdoc />
    public void Dispose()
    {
        Value = -Value;
    }
}
