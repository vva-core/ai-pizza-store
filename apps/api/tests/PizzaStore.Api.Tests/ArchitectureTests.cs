using System.Xml.Linq;

namespace PizzaStore.Api.Tests;

/// <summary>
/// Guards the layer boundaries: each project may reference only the projects listed for it.
/// Reads ProjectReference items from the .csproj files rather than the compiled assemblies,
/// because the compiler drops references whose types are never used.
/// </summary>
public class ArchitectureTests
{
    [Theory]
    [InlineData("PizzaStore.Contracts", new string[0])]
    [InlineData("PizzaStore.Data", new string[0])]
    [InlineData("PizzaStore.Core", new[] { "PizzaStore.Contracts", "PizzaStore.Data" })]
    [InlineData("PizzaStore.Api", new[] { "PizzaStore.Contracts", "PizzaStore.Core", "PizzaStore.Data" })]
    public void Layer_references_follow_the_rules(string project, string[] allowedReferences)
    {
        var actual = ProjectReferencesOf(project);

        Assert.Equal(allowedReferences.Order(), actual.Order());
    }

    private static IEnumerable<string> ProjectReferencesOf(string project)
    {
        var csproj = Path.Combine(SolutionDirectory(), "src", project, $"{project}.csproj");
        Assert.True(File.Exists(csproj), $"Project file not found: {csproj}");

        return XDocument.Load(csproj)
            .Descendants("ProjectReference")
            .Select(reference => (string)reference.Attribute("Include")!)
            .Select(path => Path.GetFileNameWithoutExtension(path.Replace('\\', '/')));
    }

    private static string SolutionDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "PizzaStore.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName
            ?? throw new InvalidOperationException("PizzaStore.slnx not found above the test output folder.");
    }
}
