# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade `ABPermissionsJSON/ABPermissionsJSON.csproj`.
4. Upgrade `ABPermissionsJSONManager/ABPermissionsJSONManager.csproj`.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded from this upgrade.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name    | Current Version | New Version | Description                                      |
|:----------------|:---------------:|:-----------:|:-------------------------------------------------|
| Newtonsoft.Json |     12.0.3      |   13.0.4    | Security vulnerability; recommended for .NET 8   |

### Project upgrade details

#### ABPermissionsJSON/ABPermissionsJSON.csproj modifications

Project properties changes:
- Convert the project file to SDK-style.
- Change target framework from `.NETFramework,Version=v4.5.2` to `net8.0`.

NuGet packages changes:
- Update `Newtonsoft.Json` from `12.0.3` to `13.0.4` to address the security vulnerability and the package upgrade recommendation.

#### ABPermissionsJSONManager/ABPermissionsJSONManager.csproj modifications

Project properties changes:
- Convert the project file to SDK-style.
- Change target framework from `.NETFramework,Version=v4.5.2` to `net8.0-windows`.