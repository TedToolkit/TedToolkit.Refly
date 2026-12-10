# TedToolkit.Refly

[![Build](https://github.com/TedToolkit/TedToolkit.Refly/actions/workflows/build.yml/badge.svg)](https://github.com/TedToolkit/TedToolkit.Refly/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/TedToolkit.Refly)](https://www.nuget.org/packages/TedToolkit.Refly)

A .NET library for holding a disposable struct in an object. `DisposableRef<T>` exposes the stored struct by writable reference and disposes that same struct when the wrapper is disposed.

## Installation

```shell
dotnet add package TedToolkit.Refly
```

## Usage

```csharp
using TedToolkit.Refly;

using var wrapped = new MyDisposableStruct().ToDisposableRef();
ref var stored = ref wrapped.Value;
stored.DoWork();
```

Disposing `wrapped` calls `Dispose()` on the struct that `stored` refers to. You can also create the wrapper with `new DisposableRef<MyDisposableStruct>(value)`.

## Migrating from `Ref<T>`

`Ref<T>` and `ToRef()` are obsolete. For mutable struct storage, replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)` from `System.Runtime.CompilerServices`. You can still write `ref var stored = ref box.Value`. To format the stored value, call `box.Value.ToString()`.

Applications using a `TedToolkit.Scopes` version that depends on Refly should keep a Refly version that exposes `Ref<T>` until they upgrade to a Scopes release that has dropped the dependency. See the [release notes](CHANGELOG.md) for the removal plan.

## Supported Frameworks

- .NET 6.0, 7.0, 8.0, 9.0, 10.0, 11.0
- .NET Framework 4.7.2, 4.8
- .NET Standard 2.0, 2.1

## License

This project is licensed under the [LGPL-3.0](COPYING.LESSER) license.
