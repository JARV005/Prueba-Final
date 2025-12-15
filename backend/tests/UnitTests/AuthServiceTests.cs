using Xunit;
using TalentoPlus.Infrastructure.Services;

namespace TalentoPlus.Tests.UnitTests
{
    public class AuthServiceTests
    {
        [Fact]
        public void GenerateToken_ReturnsValidToken()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["Jwt:Key"] = "TestKey123456789012345678901234567890"
                })
                .Build();
            
            var jwtService = new JwtService(configuration);
            
            // Act
            var token = jwtService.GenerateToken("1", "test@test.com");
            
            // Assert
            Assert.NotNull(token);
            Assert.NotEmpty(token);
        }
        
        [Fact]
        public void EmailService_SendWelcome_DoesNotThrow()
        {
            // Arrange
            var emailService = new EmailService();
            
            // Act & Assert (no debería lanzar excepción)
            var exception = Record.Exception(() => 
                emailService.SendWelcomeEmailAsync("test@test.com", "Test User"));
            
            Assert.Null(exception);
        }
    }
}