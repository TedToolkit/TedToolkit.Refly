# Release notes

## Unreleased

### Breaking changes

- `Ref<T>` and `ToRef()` have been removed. Use `System.Runtime.CompilerServices.StrongBox<T>` for mutable struct storage.
- `DisposableRef<T>` and `ToDisposableRef()` have been replaced by `DisposableStrongBox<T>` and `ToDisposableStrongBox()`. The extension method is declared in `DisposableStrongBoxExtensions`.

These changes break source and binary compatibility. Update and recompile projects and dependencies that use the old APIs.

```csharp
using System.Runtime.CompilerServices;

var value = 10;
var box = new StrongBox<int>(value);
ref int stored = ref box.Value;
stored = 42;
```

`DisposableStrongBox<T>` inherits the writable `Value` field and disposes the struct stored there. `DisposableStrongBox<T>.ToString()` forwards to the stored struct. With `StrongBox<T>`, use `box.Value.ToString()` for that behavior.

Publish a [Scopes release that removes its Refly dependency](https://github.com/TedToolkit/TedToolkit.Scopes/issues/12) before publishing this Refly release. Applications on older Scopes versions must upgrade Scopes first or keep a compatible Refly version.

### Added

`AsyncDisposableStrongBox<T>` and `ToAsyncDisposableStrongBox()` support `await using` with structs that implement `IAsyncDisposable`.
