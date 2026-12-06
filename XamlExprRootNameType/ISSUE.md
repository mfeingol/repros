# XAML C# expressions: the root element's x:Name is typed as the XAML element type, not x:Class

## Description

The page root has `x:Name="Root"` and `x:Class="...MainPage"`, and MainPage declares a bindable `ShowDetails` property. An expression that names `Root` treats it as `ContentPage` rather than `MainPage`:

| Expression | Result |
|---|---|
| `{Root.ShowDetails}` | CS1061: 'ContentPage' does not contain a definition for 'ShowDetails' |
| `{!Root.ShowDetails}` | CS1061 |
| `{Binding ShowDetails, Source={x:Reference Root}, x:DataType=local:MainPage}` | works |

## Expected

`Root` is the page instance, so it has the x:Class type and `{Root.ShowDetails}` binds to `MainPage.ShowDetails`.

## Steps to reproduce

Build the attached project. See [MainPage.xaml](MainPage.xaml).

## Environment

- Microsoft.Maui.Controls 11.0.10
- .NET SDK 11.0.100
- Android (net11.0-android), `<MauiXamlInflator>SourceGen</MauiXamlInflator>`
- The project is the default `dotnet new maui` template, with Android as the only target
