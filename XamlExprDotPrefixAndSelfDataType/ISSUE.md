# XAML C# expressions: false MAUIX2008 when x:DataType is the page itself, and the `.` prefix only works at the start

These two problems are related, so they share a repro. On a page whose `x:DataType` is its own type, MAUIX2008 rejects most expressions. The suggested workaround, the `.` BindingContext prefix, only works at the very start of an expression.

## Problem 1: MAUIX2008 for x:DataType="local:MainPage"

`MainPage` sets `BindingContext = this` and declares `x:DataType="local:MainPage"`, a common pattern when a page exposes a `ViewModel` property. In [MainPage.xaml](MainPage.xaml):

| Expression | Result |
|---|---|
| `{ViewModel.IsBusy}` | MAUIX2008: 'ViewModel' exists on both 'MainPage' and 'MainPage' |
| `{ViewModel.IsBusy == false}` | MAUIX2008 |
| `{ViewModel.IsBusy AND ViewModel.IsReady}` | MAUIX2008 |
| `{!ViewModel.IsBusy}` | compiles, correct binding |
| `{!String.IsNullOrEmpty(ViewModel.Name)}` | compiles, correct binding |
| `{.ViewModel.IsBusy == false}` | compiles |

**Expected:** no ambiguity. The "two" candidates are the same member of the same type, so there's nothing to disambiguate.

**Actual:** the error fires, but only when the expression *begins* with the member. The same member elsewhere in an expression compiles to a correct binding, so the check is also inconsistent.

## Problem 2: the `.` prefix is only honored at the start of an expression

[DotPrefixPage.xaml](DotPrefixPage.xaml) uses an ordinary view model as x:DataType, so the prefix is optional there but should be legal anywhere a member can appear:

| Expression | Result |
|---|---|
| `{.IsBusy == false}` | works |
| `{!.IsBusy}` | `SetValue(IsVisibleProperty, !.IsBusy)`: no binding, invalid C# |
| `{.IsBusy AND .IsReady}` | `__source.IsBusy && .IsReady`: CS1525 |
| `{String.IsNullOrEmpty(.Name)}` | `String.IsNullOrEmpty(.__source.Name)`: CS1001 / CS1525 |
| `{(.Name ?? '') == ''}` | `SetValue(..., (.Name ?? "") == "")`: no binding |

**Expected:** `.X` means "BindingContext member X" wherever it appears.

Together, the two problems make a self-DataType page unable to express things like `!X`, `A && B` or `F(X)` where the operand comes first, unless you rearrange the expression to dodge the check.

## Steps to reproduce

Build the attached project. The failing lines are marked with comments in both XAML files. Comment them out to see that the rest builds.

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
