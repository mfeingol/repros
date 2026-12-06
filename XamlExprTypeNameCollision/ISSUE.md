# XAML C# expressions: an identifier that is also a type name is misparsed (including a generator crash)

## Description

When an expression starts with (or passes as an argument) an identifier that is also a type name visible to XAML, the expression is parsed as a markup extension or attached property instead of C#. Properties named after their own type are very common (`Size Size`, `Trip Trip`, `Status Status`), and so are elements whose x:Name matches a type.

| Page | Expression | Result |
|---|---|---|
| [MainPage.xaml](MainPage.xaml) | `{Size == Size.Large}` | MAUIG1001 "Empty value string in markup expression" |
| [NotEqualsPage.xaml](NotEqualsPage.xaml) | `{Size != Size.Large}` | MAUIX2002 (a property named `!`), plus CS0144 from trying to construct `Microsoft.Maui.Graphics.Size` |
| [NullConditionalPage.xaml](NullConditionalPage.xaml) | `{Trip?.IsCurrent != true}` | **Generator crash:** MAUIG1001 "The given key 'Microsoft.Maui.Controls.Xaml.ElementNode' was not present in the dictionary", at (1,1) for the whole file |
| [MethodArgumentPage.xaml](MethodArgumentPage.xaml) | `{String.IsNullOrEmpty(Entry.Text)}` with `<Entry x:Name="Entry" />` | MAUIX2002 "Standalone attached property expression (Entry.Text) is not supported" |

Details:

- `Size` collides with `Microsoft.Maui.Graphics.Size`.
- `Trip` is a model type mapped into the default XAML namespace with `[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", ...)]` (see [GlobalXmlns.cs](GlobalXmlns.cs)), as apps commonly do.
- With a C# `global using` instead of XmlnsDefinition, the crash doesn't occur.

## Expected

Each of these is a valid C# expression over x:DataType members (or a named element) and should compile to a binding. The operators that follow the identifier (`==`, `!=`, `?.`), and the enclosing method-call parentheses, can't appear in a markup extension or attached-property syntax, so they should disambiguate.

At minimum, the generator shouldn't crash: the ElementNode exception hides every other diagnostic in the file.

## Steps to reproduce

Build the attached project. Each page holds one failing expression, so the errors can be seen one at a time by excluding the other pages.

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
