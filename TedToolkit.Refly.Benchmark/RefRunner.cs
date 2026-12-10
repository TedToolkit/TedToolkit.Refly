using System.Runtime.CompilerServices;

using BenchmarkDotNet.Attributes;

namespace TedToolkit.Refly.Benchmark;

/// <summary>
/// Compares two ways to store and dispose a mutable struct.
/// </summary>
[MemoryDiagnoser]
public class RefRunner
{
    private static readonly BigStruct _value = new() { Value = 1 };

    /// <summary>
    /// Stores, mutates, and disposes the struct through a <see cref="StrongBox{T}"/>.
    /// </summary>
    [Benchmark(Baseline = true)]
    public StrongBox<BigStruct> StrongBoxWithManualDisposal()
    {
        var item = new StrongBox<BigStruct>(_value);
        item.Value.Value++;
        item.Value.Dispose();
        return item;
    }

    /// <summary>
    /// Stores, mutates, and disposes the struct through a <see cref="DisposableStrongBox{TStruct}"/>.
    /// </summary>
    [Benchmark]
    public DisposableStrongBox<BigStruct> DisposableStrongBoxWithForwardedDisposal()
    {
        var item = _value.ToDisposableStrongBox();
        item.Value.Value++;
        item.Dispose();
        return item;
    }
}
