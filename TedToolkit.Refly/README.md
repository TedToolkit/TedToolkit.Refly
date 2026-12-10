# TedToolkit.Refly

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

## API Reference

### `DisposableRef<TStruct>` where `TStruct : struct, IDisposable`

Implements `IDisposable`. Disposes the wrapped struct when disposed.

| Member | Description |
|--------|-------------|
| `DisposableRef(scoped in TStruct value)` | Creates a new wrapper around the given disposable struct value. |
| `ref TStruct Value { get; }` | Returns a mutable reference to the wrapped struct. |
| `void Dispose()` | Disposes the wrapped struct. |
| `string? ToString()` | Returns the string representation of the wrapped struct. |

### `RefExtensions`

| Method | Description |
|--------|-------------|
| `DisposableRef<TStruct> ToDisposableRef<TStruct>(this TStruct)` | Extension method to wrap any disposable struct in a `DisposableRef<T>`. |

## Migrating from `Ref<T>`

`Ref<T>` and `ToRef()` are obsolete. For mutable struct storage, replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)` from `System.Runtime.CompilerServices`. You can still write `ref var stored = ref box.Value`. To format the stored value, call `box.Value.ToString()`.

Applications using a `TedToolkit.Scopes` version that depends on Refly should keep a Refly version that exposes `Ref<T>` until they upgrade to a Scopes release that has dropped the dependency.

## Supported Frameworks

- .NET 6.0, 7.0, 8.0, 9.0, 10.0, 11.0
- .NET Framework 4.7.2, 4.8
- .NET Standard 2.0, 2.1

## License

This project is licensed under the [LGPL-3.0](https://www.gnu.org/licenses/lgpl-3.0.html) license.
