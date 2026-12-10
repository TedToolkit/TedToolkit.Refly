# TedToolkit.Refly

[![Build](https://github.com/TedToolkit/TedToolkit.Refly/actions/workflows/build.yml/badge.svg)](https://github.com/TedToolkit/TedToolkit.Refly/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/TedToolkit.Refly)](https://www.nuget.org/packages/TedToolkit.Refly)

Refly provides synchronous and asynchronous disposal for structs stored in a `StrongBox<T>`. Both boxes expose the stored struct through the inherited writable `Value` field.

## Installation

```shell
dotnet add package TedToolkit.Refly
```

## Usage

### Synchronous disposal

```csharp
using TedToolkit.Refly;

using var wrapped = new MyDisposableStruct().ToDisposableStrongBox();
ref var stored = ref wrapped.Value;
stored.DoWork();
```

Disposing `wrapped` calls `Dispose()` on the struct that `stored` refers to. You can also create the wrapper with `new DisposableStrongBox<MyDisposableStruct>(value)`.

### Asynchronous disposal

Use `AsyncDisposableStrongBox<T>` with structs that implement `IAsyncDisposable`.

```csharp
using TedToolkit.Refly;

await using var wrapped = new MyAsyncDisposableStruct().ToAsyncDisposableStrongBox();
wrapped.Value.DoWork();
```

`DisposeAsync()` invokes disposal on the stored struct and returns its `ValueTask`.

## Migrating from earlier versions

- Replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)` from `System.Runtime.CompilerServices`. Use `box.Value.ToString()` to format the stored value.
- Replace `DisposableRef<T>` with `DisposableStrongBox<T>` and `ToDisposableRef()` with `ToDisposableStrongBox()`. For explicit static calls, use `DisposableStrongBoxExtensions`.

Applications using a Scopes release that depends on Refly must upgrade Scopes before adopting this Refly version or stay on a compatible Refly version. See the [release notes](CHANGELOG.md) for compatibility details.

## Supported Frameworks

- .NET 6.0, 7.0, 8.0, 9.0, 10.0, 11.0
- .NET Framework 4.7.2, 4.8
- .NET Standard 2.0, 2.1

Refly uses `Microsoft.Bcl.AsyncInterfaces` to provide the async API on .NET Framework and .NET Standard 2.0.

## License

This project is licensed under the [LGPL-3.0](COPYING.LESSER) license.
