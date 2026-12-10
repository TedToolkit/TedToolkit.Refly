// -----------------------------------------------------------------------
// <copyright file="DisposableStrongBox.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the LGPL-3.0 license. See COPYING, COPYING.LESSER file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using System.Runtime.CompilerServices;

namespace TedToolkit.Refly;

/// <summary>
/// Represents a <see cref="StrongBox{TStruct}"/> that disposes its stored struct in place.
/// </summary>
/// <typeparam name="TStruct">The type of the disposable struct to store.</typeparam>
/// <param name="value">The initial struct value to copy into the box.</param>
public sealed class DisposableStrongBox<TStruct>(scoped in TStruct value)
    : StrongBox<TStruct>(value), IDisposable
    where TStruct : struct, IDisposable
{
    /// <summary>
    /// Disposes the struct currently stored in <see cref="StrongBox{TStruct}.Value"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        Value.Dispose();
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