# ![Icon](https://raw.githubusercontent.com/jirikostiha/godot-sharp-some/main/src/code/GodotSharpSome.Drawing2D/icon-48.png) Godot Sharp Some

[![NuGet Downloads](https://img.shields.io/nuget/dt/GodotSharpSome.Drawing2D.svg)](https://www.nuget.org/packages/GodotSharpSome.Drawing2D/)
![GitHub repo size](https://img.shields.io/github/repo-size/jirikostiha/godot-sharp-some)
![GitHub code size](https://img.shields.io/github/languages/code-size/jirikostiha/godot-sharp-some)
[![Documentation](https://img.shields.io/badge/docs-DocFX-blue.svg)](https://jirikostiha.github.io/godot-sharp-some/)  
[![Build](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/build.yml/badge.svg)](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/build.yml)
[![Code Analysis](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/code-analysis.yml/badge.svg)](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/code-analysis.yml)
[![Code Lint](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/lint-code.yml/badge.svg)](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/lint-code.yml)
[![Documentation Lint](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/lint-docs.yml/badge.svg)](https://github.com/jirikostiha/godot-sharp-some/actions/workflows/lint-docs.yml)

A set of extensions for the custom drawing API in [Godot engine](https://github.com/godotengine/godot). It simplifies script drawing.

## Documentation

Full API reference, guides, and performance benchmarks are available on the [Documentation Website](https://jirikostiha.github.io/godot-sharp-some/).
Run `run-example.cmd` to build and start the examples in Godot.

## Versions

| Godot .NET.Sdk | .Net           | Branch  | Version  | Nuget (GodotSharpSome.) | Asset Library (GodotSharpSome.) |
| :------------: | :------------: | :-----: | :------: | :---------------------- | :------------------------------ |
| 4.8            | net10.0        | sdk_4.8 | 1.0.0    | [Drawing2D][d2d-100]    | [Drawing2D][al-100]             |
| 4.1            | net8.0         | sdk_4.1 | 0.25.0   | [Drawing2D][d2d-025]    | [Drawing2D][al-025]             |
| 3.3            | netstandard2.0 | sdk_3.3 | 0.19.3.1 | [Drawing2D][d2d-019]    | [Drawing2D][al-019]             |

[al-100]: https://godotengine.org/asset-library/asset/1748
[al-025]: https://godotengine.org/asset-library/asset/2017
[al-019]: https://godotengine.org/asset-library/asset/1643
[d2d-100]: https://www.nuget.org/packages/GodotSharpSome.Drawing2D/1.0.0
[d2d-025]: https://www.nuget.org/packages/GodotSharpSome.Drawing2D/0.25.0
[d2d-019]: https://www.nuget.org/packages/GodotSharpSome.Drawing2D/0.19.3.1

## Libraries

| Library | Use for |
| :------ | :------ |
| [Drawing2D](https://github.com/jirikostiha/godot-sharp-some/blob/main/src/code/GodotSharpSome.Drawing2D/readme.md) | shapes, arrows, dots and lines of many types |
| [Grids2D](https://github.com/jirikostiha/godot-sharp-some/blob/main/src/code/GodotSharpSome.Grids2D/readme.md) | grids on any `CanvasItem` or as a control; needs Drawing2D |

Each library is a NuGet package of its own.

## Features

Includes CanvasItem extensions for drawing various plane shapes and Multiline class extending possibilities of drawing API.
Shapes can be antialiased and the point collections can be handled as spans, without copies and allocations.  
List of [features](https://github.com/jirikostiha/godot-sharp-some/blob/main/docs/features.md).

![Shapes and connections](https://raw.githubusercontent.com/jirikostiha/godot-sharp-some/main/docs/images/primitives_animation.gif)
![Dots, mirroring, strings and vectors](https://raw.githubusercontent.com/jirikostiha/godot-sharp-some/main/docs/images/dots_and_lines_animation.gif)

Would you like to [see usage examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage)?

## Setup

Add [nuget package](https://www.nuget.org/packages/GodotSharpSome.Drawing2D)
to your project.

Godot project's `.csproj` file should look like this:

```xml
<Project Sdk="Godot.NET.Sdk/4.8.0">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <EnableDynamicLoading>true</EnableDynamicLoading>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="GodotSharpSome.Drawing2D" Version="X.X.X" />
  </ItemGroup>
</Project>
```

'X.X.X' is required version.

## AI agents

The [agent skill](https://github.com/jirikostiha/godot-sharp-some/blob/main/skills/godot-sharp-some/SKILL.md) teaches an AI coding agent to use the library well.
Copy it into the skills folder of the project, or let the agent read it from the link.

## Contributing

Any ideas, contributions and bug reports are welcome!

For new idea create an [issue](https://github.com/jirikostiha/godot-sharp-some/issues/new/choose).  
For bug report create an [issue](https://github.com/jirikostiha/godot-sharp-some/issues/new/choose).  
For contribution create a [pull request](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/creating-a-pull-request).  

[Conventions](https://github.com/jirikostiha/godot-sharp-some/blob/main/docs/conventions.md)  

## License

Project is under [MIT](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE) license.
