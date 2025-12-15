using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace TalentoPlus.Tests.IntegrationTests
{
    public class EmpleadosControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public EmpleadosControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetEmpleados_WithoutToken_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();
            
            // Act
            var response = await client.GetAsync("/api/Empleados");
            
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        
        [Fact]
        public async Task GetDepartamentos_WithoutToken_ReturnsOk()
        {
            // Arrange
            var client = _factory.CreateClient();
            
            // Act
            var response = await client.GetAsync("/api/Departamentos");
            
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}