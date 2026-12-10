// -----------------------------------------------------------------------
// <copyright file="DisposableStrongBoxExtensions.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the LGPL-3.0 license. See COPYING, COPYING.LESSER file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using System.Runtime.CompilerServices;

namespace TedToolkit.Refly;

/// <summary>
/// Provides extension methods for creating synchronously and asynchronously disposable strong boxes.
/// </summary>
public static class DisposableStrongBoxExtensions
{
    /// <summary>
    /// Copies the struct into a new box that owns its disposal.
    /// </summary>
    /// <param name="value">The initial struct value to copy into the box.</param>
    /// <typeparam name="TStruct">The type of the disposable struct to store.</typeparam>
    /// <returns>A new <see cref="DisposableStrongBox{TStruct}"/> holding the value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DisposableStrongBox<TStruct> ToDisposableStrongBox<TStruct>(this TStruct value)
        where TStruct : struct, IDisposable
    {
        return new(in value);
    }

    /// <summary>
    /// Copies the struct into a new box that owns its asynchronous disposal.
    /// </summary>
    /// <param name="value">The initial struct value to copy into the box.</param>
    /// <typeparam name="TStruct">The type of the asynchronously disposable struct to store.</typeparam>
    /// <returns>A new <see cref="AsyncDisposableStrongBox{TStruct}"/> holding the value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static AsyncDisposableStrongBox<TStruct> ToAsyncDisposableStrongBox<TStruct>(this TStruct value)
        where TStruct : struct, IAsyncDisposable
    {
        return new(in value);
    }
}