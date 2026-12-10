// -----------------------------------------------------------------------
// <copyright file="AsyncDisposableStrongBox.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the LGPL-3.0 license. See COPYING, COPYING.LESSER file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using System.Runtime.CompilerServices;

namespace TedToolkit.Refly;

/// <summary>
/// Represents a <see cref="StrongBox{TStruct}"/> that starts asynchronous disposal on its stored struct.
/// </summary>
/// <typeparam name="TStruct">The type of the asynchronously disposable struct to store.</typeparam>
/// <param name="value">The initial struct value to copy into the box.</param>
public sealed class AsyncDisposableStrongBox<TStruct>(scoped in TStruct value)
    : StrongBox<TStruct>(value), IAsyncDisposable
    where TStruct : struct, IAsyncDisposable
{
    /// <summary>
    /// Invokes asynchronous disposal on the struct currently stored in <see cref="StrongBox{TStruct}.Value"/>.
    /// </summary>
    /// <returns>The disposal operation returned by the stored struct.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ValueTask DisposeAsync()
    {
        return Value.DisposeAsync();
    }

    /// <summary>
    /// Returns the string representation of the stored struct.
    /// </summary>
    /// <returns>The result of calling <see cref="object.ToString"/> on the stored struct.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string? ToString()
    {
        return Value.ToString();
    }
}