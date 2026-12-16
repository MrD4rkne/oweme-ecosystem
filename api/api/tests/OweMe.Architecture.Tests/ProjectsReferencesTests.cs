using System.Reflection;
using NetArchTest.Rules;

namespace OweMe.Architecture.Tests;

public class ProjectsReferencesTests
{
    private const string ApplicationNamespace = "OweMe.Application";
    private const string DomainNamespace = "OweMe.Domain";
    private const string InfrastructureNamespace = "OweMe.Infrastructure";
    private const string PersistenceNamespace = "OweMe.Persistence";
    private const string PresentationNamespace = "OweMe.Api";

    [Theory]
    [InlineData(DomainNamespace, new[] { ApplicationNamespace, InfrastructureNamespace, PersistenceNamespace, PresentationNamespace })]
    [InlineData(ApplicationNamespace, new[] { InfrastructureNamespace, PersistenceNamespace, PresentationNamespace })]
    [InlineData(InfrastructureNamespace, new[] { PersistenceNamespace, PresentationNamespace })]
    [InlineData(PersistenceNamespace, new[] { InfrastructureNamespace, PresentationNamespace })]
    public void Project_ShouldNot_HaveDependencyOnOuterProjects(string projectName, string[] forbidden)
    {
        // Arrange
        var assembly = Assembly.Load(projectName);

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(projectName)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"{projectName} depends on outer projects: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Endpoints_ShouldNot_DependOnPersistence()
    {
        // Arrange
        var assembly = Assembly.Load(PresentationNamespace);
        var endpoints = Types.InAssembly(assembly).That().ResideInNamespace("OweMe.Api.Endpoints");
        Assert.NotEmpty(endpoints.GetTypes());

        // Act
        var result = endpoints
            .ShouldNot()
            .HaveDependencyOnAny(PersistenceNamespace, "Microsoft.EntityFrameworkCore")
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"Endpoints must go through IMessageBus, not the DbContext: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
