using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace TalentoPlus.Tests.IntegrationTests
{
    public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public AuthControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new { NumeroDocumento = "invalid", Email = "invalid@test.com" };
            var content = new StringContent(JsonSerializer.Serialize(loginRequest), 
                Encoding.UTF8, "application/json");
            
            // Act
            var response = await _client.PostAsync("/api/Auth/login", content);
            
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        
        [Fact]
        public async Task GetDepartamentos_ReturnsOk()
        {
            // Act
            var response = await _client.GetAsync("/api/Departamentos");
            
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}