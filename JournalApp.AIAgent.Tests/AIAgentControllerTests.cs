using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace JournalApp.AIAgent.Tests;

[TestClass]
public class AIAgentControllerTests
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AIAgentControllerTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, conf) =>
                {
                    conf.AddUserSecrets<AIAgentControllerTests>();
                });
            });
        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task GetPrompt_WithHistory_ReturnsOk()
    {
        // Arrange
        var request = new PromptRequest
        {
            History = new List<string> { "I had a great day today.", "I learned about integration testing." }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/AIAgent/prompt", request);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var promptResponse = await response.Content.ReadFromJsonAsync<PromptResponse>();
        Assert.IsNotNull(promptResponse);
        Assert.IsFalse(string.IsNullOrEmpty(promptResponse.Text));
    }
}
