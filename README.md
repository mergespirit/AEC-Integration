# AEC Integration — scaffold

This workspace contains a minimal .NET 8 solution scaffold for the Senior AEC Dev task.

Quick setup (run from repository root):

```bash
dotnet new sln -n AECIntegration
dotnet new console -o src/StartUp -n StartUp --framework net8.0
dotnet new classlib -o src/Business -n Business
dotnet new classlib -o src/Domain -n Domain
dotnet sln add src/Domain/Domain.csproj src/Business/Business.csproj src/StartUp/StartUp.csproj
dotnet add src/Domain/Domain.csproj package Xbim.Ifc
dotnet restore
dotnet run --project src/StartUp/StartUp.csproj -- Sample.ifc
```

Notes:
- `src/Domain` contains `IfcReader` and the `IFCElement` model.
- `src/Business` contains `IFCProcessor` which calls the domain reader and saves JSON.
- `src/StartUp` contains the console entry point that invokes the business layer.

After running, the JSON will be produced alongside the input IFC file as `Sample.json`.
