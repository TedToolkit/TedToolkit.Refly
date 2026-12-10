# TedToolkit.Refly

`DisposableStrongBox<T>` extends the .NET `StrongBox<T>` with disposal for struct values. Edit the struct through the inherited `Value` field and dispose the box to dispose that same struct.

## Installation

```shell
dotnet add package TedToolkit.Refly
```

## Usage

```csharp
using TedToolkit.Refly;

using var wrapped = new MyDisposableStruct().ToDisposableStrongBox();
ref var stored = ref wrapped.Value;
stored.DoWork();
```

Disposing `wrapped` calls `Dispose()` on the struct that `stored` refers to. You can also create the wrapper with `new DisposableStrongBox<MyDisposableStruct>(value)`.

## API Reference

### `DisposableStrongBox<TStruct>` where `TStruct : struct, IDisposable`

| Member | Description |
|--------|-------------|
| `DisposableStrongBox(scoped in TStruct value)` | Creates a new wrapper around the given disposable struct value. |
| `TStruct Value` | Inherited writable field. Use `ref var stored = ref box.Value` to edit the stored struct through a reference. |
| `void Dispose()` | Disposes the wrapped struct. |
| `string? ToString()` | Returns the string representation of the wrapped struct. |

### `DisposableStrongBoxExtensions`

| Method | Description |
|--------|-------------|
| `DisposableStrongBox<TStruct> ToDisposableStrongBox<TStruct>(this TStruct)` | Extension method to wrap any disposable struct in a `DisposableStrongBox<T>`. |

## Migrating from earlier versions

- Replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)` from `System.Runtime.CompilerServices`. Use `box.Value.ToString()` to format the stored value.
- Replace `DisposableRef<T>` with `DisposableStrongBox<T>` and `ToDisposableRef()` with `ToDisposableStrongBox()`. For explicit static calls, use `DisposableStrongBoxExtensions`.

Applications using a Scopes release that depends on Refly must upgrade Scopes before adopting this Refly version or stay on a compatible Refly version.

## Supported Frameworks

- .NET 6.0, 7.0, 8.0, 9.0, 10.0, 11.0
- .NET Framework 4.7.2, 4.8
- .NET Standard 2.0, 2.1

## License

This project is licensed under the [LGPL-3.0](https://www.gnu.org/licenses/lgpl-3.0.html) license.
