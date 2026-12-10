---
name: share-mutable-struct-state
description: >-
  Use StrongBox<T> for shared mutable struct storage or TedToolkit.Refly when a wrapper must dispose its stored struct.
---

# Share Mutable Struct State

The boxes copy the initial struct value into shared storage. Holders of the same wrapper can then read or mutate that stored value.

## Workflow

- Use `StrongBox<T>` from `System.Runtime.CompilerServices` when callers need shared mutable storage.
- Use `ToDisposableStrongBox()` with `IDisposable` structs and `using`.
- Use `ToAsyncDisposableStrongBox()` with `IAsyncDisposable` structs and `await using`.
- Take a writable reference to `Value` when updating through a local so the mutation reaches the stored struct.

## Shared storage

```csharp
using System.Runtime.CompilerServices;

var box = new StrongBox<int>(10);
ref int stored = ref box.Value;
stored = 42;
Console.WriteLine(box.Value); // 42
```

## Owned disposal

```csharp
using TedToolkit.Refly;

using var wrapped = new MyDisposableStruct().ToDisposableStrongBox();
ref var stored = ref wrapped.Value;
stored.DoWork();
```

```csharp
using TedToolkit.Refly;

await using var wrapped = new MyAsyncDisposableStruct().ToAsyncDisposableStrongBox();
wrapped.Value.DoWork();
```

## Check the result

Exercise two holders of the same wrapper and verify that both observe a by-reference mutation. For either disposable box, check that disposal operates on the stored value after the mutation.
