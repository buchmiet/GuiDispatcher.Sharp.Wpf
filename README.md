# GuiDispatcher.Sharp.Wpf

WPF implementation of
[GuiDispatcher.Sharp](https://www.nuget.org/packages/GuiDispatcher.Sharp) for
**.NET 10 on Windows**.

Use this adapter in WPF applications that need to expose the UI thread through
the platform-neutral `IGuiDispatcher` and `IGuiTimer` contracts.

## Install

```xml
<PackageReference Include="GuiDispatcher.Sharp.Wpf" Version="1.1.*" />
```

This package pulls in `GuiDispatcher.Sharp` 1.1.2 or later, below 2.0. WPF is
provided by the `Microsoft.WindowsDesktop.App.WPF` framework included with
.NET for Windows.

## Usage

Register the application dispatcher explicitly when constructing services:

```csharp
using GuiDispatcher.Sharp.Contracts;
using GuiDispatcher.Sharp.Wpf;

services.AddSingleton<IGuiDispatcher>(
    _ => new WpfGuiDispatcher(Application.Current.Dispatcher));
```

The parameterless constructor is also suitable when dependency injection
creates the service on the WPF UI thread:

```csharp
services.AddSingleton<IGuiDispatcher, WpfGuiDispatcher>();
```

If no `Application` exists, the parameterless constructor requires a dispatcher
to have already been created on the current thread. Passing the dispatcher
explicitly avoids accidentally binding the adapter to a worker thread.

```csharp
await dispatcher.InvokeAsync(() =>
{
    viewModel.Apply(result);
});

using var timer = dispatcher.CreateTimer(TimeSpan.FromSeconds(1));
timer.Tick += (_, _) => viewModel.Refresh();
timer.Start();
```

`InvokeAsync(Func<Task>)` unwraps WPF's `DispatcherOperation<Task>`, so the
returned task completes only after the asynchronous callback finishes.

## Requirements

- Windows
- .NET 10 (`net10.0-windows`)
- WPF

## NuGet publishing

Publishing uses NuGet Trusted Publishing from GitHub Actions, without a stored
API key. Configure this policy on nuget.org before pushing the first release
tag:

| Field | Value |
|-------|-------|
| Repository owner | `buchmiet` |
| Repository | `GuiDispatcher.Sharp.Wpf` |
| Workflow file | `publish-nuget.yml` |
| Environment | `production` |

### Releasing

Releases are cut by pushing a `vX.Y.Z` tag. Before tagging:

1. Bump `<Version>` in `GuiDispatcher.Sharp.Wpf.csproj`.
2. Move the relevant `[Unreleased]` entries in `CHANGELOG.md` into a dated
   release section.
3. Commit both changes.
4. Tag and push: `git tag vX.Y.Z && git push origin vX.Y.Z`.

For a coordinated release of the complete package family, follow the
[family release guide](https://github.com/buchmiet/GuiDispatcher.Sharp/blob/main/RELEASING_FAMILY.md).
