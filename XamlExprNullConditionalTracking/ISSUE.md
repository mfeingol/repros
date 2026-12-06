# XAML C# expressions: members after `?.` aren't tracked for change notification

## Description

When a XAML C# expression uses the null-conditional operator, the generated `TypedBinding` only subscribes to the members before the first `?.`. Changes to members after it never update the target.

Without `?.` the same expression tracks the whole path. `{Binding}` with the same path is null-safe and also tracks the whole path. So `?.`, the natural way to write a null-safe expression, silently produces a binding that goes stale.

## Steps to reproduce

1. Build and run the attached project on Android.
2. Tap **Rename Child** (it sets `Child.Name`, which raises PropertyChanged).
3. Tap **Add item** (it adds to the `ObservableCollection Items`).

## Expected

Rows 1–3 all show "Renamed 1", and rows 4–6 all show the new count or "has items".

## Actual

| Row | XAML | After the taps |
|---|---|---|
| 1 | `{Binding Child.Name}` | Renamed 1 |
| 2 | `{Child.Name ?? '(none)'}` | Renamed 1 |
| 3 | `{Child?.Name ?? '(none)'}` | **Alice** (stale) |
| 4 | `{Binding Items.Count}` | 2 |
| 5 | `{Items.Count > 0 ? 'has items' : 'empty'}` | has items |
| 6 | `{Items?.Count > 0 ? 'has items' : 'empty'}` | **empty** (stale) |

## Generated code

Row 2 (correct): handlers for `Child` and `Child.Name`:

```csharp
__source => (__source.Child.Name ?? "(none)", true),
null,
new[] {
    new(static __source => __source, "Child"),
    new(static __source => __source.Child, "Name")
}
```

Row 3 (wrong): handler for `Child` only:

```csharp
__source => (__source.Child?.Name ?? "(none)"!, true),
null,
new[] {
    new(static __source => __source, "Child")
}
```

Row 6 has the same problem: it gets only an `Items` handler, with no `Items.Count` handler. For comparison, row 4's compiled `{Binding}` generates `source.Items?.Count ?? default` with handlers for both `Items` and `Items.Count`.

## Notes

The handler chain for `a?.b` should be the same as for `a.b`. The handler lambda for the inner part (`__source => __source.Child`) can return null, and `TypedBinding` already handles a null part.

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
