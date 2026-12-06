# XAML C# expressions: AND/OR aliases rewrite C#'s `and`/`or` pattern combinators

## Description

Expressions support `AND`/`OR` as XML-friendly aliases for `&&`/`||`, and the aliases are case-insensitive. As a result, the lowercase `and`/`or` C# pattern combinators are also rewritten, which breaks valid pattern expressions.

| Expression | Generated | Result |
|---|---|---|
| `{Name is null or ''}` | `Name is null \|\| ""` | CS0019 |
| `{Count is &gt; 0 and &lt; 10}` | `Count is > 0 && < 10` | CS1525 |

## Expected

Inside a pattern (after `is`, or in a switch arm), `and`/`or` keep their C# meaning. Alternatively, only the uppercase `AND`/`OR` act as aliases. Lowercase `and`/`or` can only be pattern combinators in C#, so treating them as aliases adds nothing.

## Steps to reproduce

Build the attached project. See [MainPage.xaml](MainPage.xaml).

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
