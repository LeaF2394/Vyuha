# BundleBuilder API

## Overview

`TPF.Editor.BundleBuilder` is a public class introduced in **Editor 1.1** and unchanged in **Editor 1.2**. It remains an **empty implementation**: the class body contains only whitespace, with no fields, properties, methods, events, nested types, attributes or `using` directives. This page records the visible surface and compile prerequisites exactly as the source stands — it makes no promises about future features.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Editor` |
| Type | `public class BundleBuilder` |
| Since | 1.1 (2026-12-02); unchanged in 1.2 |
| License | MIT (source SPDX header) |
| Base class | Implicit `System.Object` |
| Interfaces / attributes | None |
| Dependencies | No `using`; implicit BCL only |
| Nullability | No `#nullable enable`, no nullable annotations |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Declaration

```csharp
namespace TPF.Editor {
    public class BundleBuilder {

    }
}
```

## Public members

No members are declared explicitly. The compiler generates a default `public` parameterless constructor because the class is `public` and declares no constructor:

| Member | Origin | Description |
| --- | --- | --- |
| `BundleBuilder()` | Compiler-generated | `public` parameterless constructor; callers can `new` the type |

The only other public members are those inherited from `System.Object`: `ToString()`, `Equals(object)`, `GetHashCode()`, `GetType()`.

## Type characteristics

| Trait | State | Effect |
| --- | --- | --- |
| Non-`static` | Yes | Instantiable; variables and fields of this type are allowed |
| Non-`sealed` | Yes | Can be subclassed; derived types can use the generated base constructor |
| Non-`abstract` | Yes | `new BundleBuilder()` is legal |
| No `[InitializeOnLoad]` | Yes | Editor load triggers no automatic behavior |
| Empty implementation | Yes | Construction has no side effects: no event subscriptions, no `EditorPrefs` access, no logging, no resource access |

The name suggests future build-related logic, but 1.2 contains no implementation. Callers must not assume any bundle-building capability. The 1.2 build capability lives in [`VersionControl`](VersionControl.md) / `VersionBuildController` instead.

## Usage

```csharp
using TPF.Editor;

public static class Example {
    public static void Run() {
        BundleBuilder builder = new BundleBuilder();
    }
}
```

The example only demonstrates that the type is instantiable. `builder` has no custom members to call, and creating it does not change editor state.

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| Assembly placement | The file references neither `UnityEditor` nor `UnityEngine`; it compiles in any editor assembly. By namespace it still belongs to the editor toolset. |
| Relation to other 1.2 modules | Does not call `EditorIO.Log`, does not touch `EditorPrefsKey` constants, and does not interact with `CompilationTime` or `VersionControl`. It is therefore unaffected by the Unity 6000.4+ gate in [EditorIO.md](EditorIO.md). |
| Nullable annotations | No `?`, so no CS8632 warning from this file |
| Empty-class analyzers | Some static analyzers may flag an empty class; this is an analyzer rule, not a compile error |
| API stability | Unchanged since 1.1; adding members later will change the public surface |

## Related documentation

- [VersionControl.md](VersionControl.md): the 1.2 build pipeline (unrelated to this placeholder).
- [EditorIO.md](EditorIO.md): editor log wrapper.
- [CompilationTime.md](CompilationTime.md): compilation timing and serial maintenance.
- [EditorPrefsKey.md](EditorPrefsKey.md): `EditorPrefs` key constants.
- [CHANGELOG.md](CHANGELOG.md): version history.
