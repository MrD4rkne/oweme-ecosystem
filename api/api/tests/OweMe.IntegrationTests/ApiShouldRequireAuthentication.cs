using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OweMe.Api.Endpoints.Groups;
using OweMe.Application.Groups.Commands.Create;
using OweMe.Application.Personas.Commands.Create;
using OweMe.Domain.Users;
using OweMe.IntegrationTests.Authentication;
using Shouldly;

namespace OweMe.IntegrationTests;

public sealed class ApiShouldRequireAuthentication(OweMeApi api, ITestOutputHelper output)
{
    private readonly WebApplicationFactory<Program> _api = api.WithTestLogging(output);

    private async Task VerifyEndpointRequiresAuthentication(Func<HttpClient, Task<HttpResponseMessage>> requestFunc)
    {
        // Arrange
        var client = _api.CreateClient()
            .AsAnonymous();

        // Act
        var response = await requestFunc(client);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task For_GetGroupsByIdEndpoint()
    {
        await VerifyEndpointRequiresAuthentication(client => client.GetAsync($"/api/groups/{Guid.NewGuid()}"));
    }

    [Fact]
    public async Task For_CreateGroupEndpoint()
    {
        var group = new CreateGroupCommand
        {
            Name = "Test Group",
            Description = "Test Description"
        };

        await VerifyEndpointRequiresAuthentication(client => client.PostAsync("/api/groups",
            new StringContent(JsonSerializer.Serialize(group), Encoding.UTF8, "application/json")));
    }

    [Fact]
    public async Task For_AnonymousAddMemberRequest_Should_ReturnUnauthorized()
    {
        // Arrange
        var request = new AddMemberEndpoint.AddGroupMemberRequest(new PersonaId(Guid.NewGuid()));

        // Act and Assert
        await VerifyEndpointRequiresAuthentication(client => client.PostAsync(
            $"/api/groups/{Guid.NewGuid()}/members",
            new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json"),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task For_AnonymousCreatePersonaRequest_Should_ReturnUnauthorized()
    {
        // Arrange
        var request = new CreatePersonaCommand { Name = "Test Persona" };

        // Act and Assert
        await VerifyEndpointRequiresAuthentication(client => client.PostAsync(
            "/api/personas",
            new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json"),
            TestContext.Current.CancellationToken));
    }
}
