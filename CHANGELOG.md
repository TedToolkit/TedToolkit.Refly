# Release notes

## Unreleased

### Deprecated

`Ref<T>` and `ToRef()` now produce compiler warnings. Existing binaries can still use either API. For mutable struct storage, replace `value.ToRef()` or `new Ref<T>(value)` with `new StrongBox<T>(value)`.

```csharp
using System.Runtime.CompilerServices;

var value = 10;
var box = new StrongBox<int>(value);
ref int stored = ref box.Value;
stored = 42;
```

The `Value` field still supports writable references. If you relied on `Ref<T>.ToString()` forwarding to the stored struct, use `box.Value.ToString()`. Use `DisposableRef<T>` or `ToDisposableRef()` when the wrapper must dispose the stored struct.

### Planned breaking release

Removing `Ref<T>` and `ToRef()` will break source and binary compatibility. Migrate and recompile projects that use either API, including dependencies compiled against them.

Publish a [`TedToolkit.Scopes` release](https://github.com/TedToolkit/TedToolkit.Scopes/issues/12) that uses `StrongBox<TScope>` in `ValueScope<TScope>` and drops its Refly dependency before publishing the removal. Applications on older Scopes releases must upgrade Scopes first or stay on a Refly version that exposes `Ref<T>`.
