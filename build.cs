#:package Isotope.DotNet
// The build of this repository: `dotnet run build.cs` lists the targets, `dotnet run build.cs -- test pack`
// runs what CI runs.
using Isotope;

return await new RepoBuild(args).Run();

partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    const string Solution = "MarkdownInk.slnx";

    string Configuration => Option("Release"); // --configuration
    string PackageVersion => Option("");       // --package-version, given by the release; MinVer decides otherwise

    [Target]
    Cmd Restore() => DotNet.Restore(Solution);

    [Target, After(nameof(Restore))]
    Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true, extra: VersionArgs);

    [Target, After(nameof(Compile))]
    Cmd Test() => DotNet.Test(configuration: Configuration, noBuild: true, extra: ["--solution", Solution]);

    // Only the MCP server is published to nuget.org: the release pushes everything in nupkg/.
    [Target, After(nameof(Compile))]
    Cmd Pack() => DotNet.Pack("src/MarkdownInk.Mcp", Configuration, noBuild: true, output: "nupkg", extra: VersionArgs);

    string[] VersionArgs => PackageVersion is "" ? [] : [$"-p:MinVerVersionOverride={PackageVersion}"];
}
