# XAML C# expressions: a member after `?.` is rewritten as a BindingContext member

## Description

The generator prefixes BindingContext members with `__source.`. After a `?.`, it also applies that prefix to a member name that happens to exist on the BindingContext type, even though the member belongs to the left-hand object.

`MainViewModel` and `Person` both have `Name`:

| Expression | Generated | Result |
|---|---|---|
| `{Child?.Name != null}` | `__source.Child?.__source.Name != null` | CS1061: 'Person' does not contain a definition for '__source' |
| `{Child?.Name ?? '(none)'}` | `__source.Child?.__source.Name ?? "(none)"` | CS1061 |
| `{Child.Name != null}` | `__source.Child.Name != null` | correct |

The generated handler list is also wrong: it tracks `MainViewModel.Name` rather than `Person.Name`.

A related case in the same file is a property named after its own enum type (the C# "Color Color" rule):

| Expression | Generated | Result |
|---|---|---|
| `{Mood == Mood.Happy}` | `__source.Mood == __source.Mood.Happy` | CS0176: member 'Mood.Happy' cannot be accessed with an instance reference (plus a MAUIX2011 warning) |

C# resolves `Mood.Happy` to the enum member in this case, and the generator should leave it unprefixed.

## Expected

- A member access after `.` or `?.` is never prefixed.
- For `X.Y` where `X` is both a property and a type, C#'s Color Color rule applies.

## Steps to reproduce

Build the attached project. See the comments in [MainPage.xaml](MainPage.xaml).

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
