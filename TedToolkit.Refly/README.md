# TedToolkit.Refly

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

## API Reference

### `DisposableStrongBox<TStruct>` where `TStruct : struct, IDisposable`

| Member | Description |
|--------|-------------|
| `DisposableStrongBox(scoped in TStruct value)` | Creates a new wrapper around the given disposable struct value. |
| `TStruct Value` | Inherited writable field. Use `ref var stored = ref box.Value` to edit the stored struct through a reference. |
| `void Dispose()` | Disposes the wrapped struct. |
| `string? ToString()` | Returns the string representation of the wrapped struct. |

### `AsyncDisposableStrongBox<TStruct>` where `TStruct : struct, IAsyncDisposable`

| Member | Description |
|--------|-------------|
| `AsyncDisposableStrongBox(scoped in TStruct value)` | Creates a new box containing a copy of the given struct. |
| `TStruct Value` | Inherited writable field. |
| `ValueTask DisposeAsync()` | Returns the disposal operation started on the stored struct. |
| `string? ToString()` | Returns the string representation of the stored struct. |

### `DisposableStrongBoxExtensions`

| Method | Description |
|--------|-------------|
| `DisposableStrongBox<TStruct> ToDisposableStrongBox<TStruct>(this TStruct)` | Creates a box for a struct that implements `IDisposable`. |
| `AsyncDisposableStrongBox<TStruct> ToAsyncDisposableStrongBox<TStruct>(this TStruct)` | Creates a box for a struct that implements `IAsyncDisposable`. |

## Migrating from earlier versions

- Replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)` from `System.Runtime.CompilerServices`. Use `box.Value.ToString()` to format the stored value.
- Replace `DisposableRef<T>` with `DisposableStrongBox<T>` and `ToDisposableRef()` with `ToDisposableStrongBox()`. For explicit static calls, use `DisposableStrongBoxExtensions`.

Applications using a Scopes release that depends on Refly must upgrade Scopes before adopting this Refly version or stay on a compatible Refly version.

## Supported Frameworks

- .NET 6.0, 7.0, 8.0, 9.0, 10.0, 11.0
- .NET Framework 4.7.2, 4.8
- .NET Standard 2.0, 2.1

Refly uses `Microsoft.Bcl.AsyncInterfaces` to provide the async API on .NET Framework and .NET Standard 2.0.

## License

This project is licensed under the [LGPL-3.0](https://www.gnu.org/licenses/lgpl-3.0.html) license.
