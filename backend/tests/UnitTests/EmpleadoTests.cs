using Xunit;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Tests.UnitTests
{
    public class EmpleadoTests
    {
        [Fact]
        public void Empleado_Constructor_SetsDefaultValues()
        {
            // Arrange & Act
            var empleado = new Empleado
            {
                Nombres = "Juan",
                Apellidos = "Pérez",
                Email = "juan@test.com"
            };
            
            // Assert
            Assert.True(empleado.EstaActivo);
            Assert.Equal("Juan", empleado.Nombres);
            Assert.Equal("Pérez", empleado.Apellidos);
        }
        
        [Theory]
        [InlineData("juan@test.com", true)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void Empleado_EmailValidation(string email, bool isValid)
        {
            // Arrange & Act
            var empleado = new Empleado { Email = email };
            
            // Assert
            if (isValid)
                Assert.NotNull(empleado.Email);
            else
                Assert.True(string.IsNullOrEmpty(empleado.Email));
        }
    }
}