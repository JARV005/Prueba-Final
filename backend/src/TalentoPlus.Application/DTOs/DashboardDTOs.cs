namespace TalentoPlus.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalEmpleados { get; set; }
        public int EmpleadosActivos { get; set; }
        public int EmpleadosVacaciones { get; set; }
        public int EmpleadosInactivos { get; set; }
        public int EmpleadosPorDepartamento { get; set; }
        public string DepartamentoTop { get; set; } = string.Empty;
        public decimal SalarioPromedio { get; set; }
        public Dictionary<string, int> EmpleadosPorDepartamentoDetalle { get; set; } = new();
        public List<CargoCountDto> EmpleadosPorCargo { get; set; } = new();
        public List<EstadoCountDto> EmpleadosPorEstado { get; set; } = new();
    }

    public class CargoCountDto
    {
        public string Cargo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class EstadoCountDto
    {
        public string Estado { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class AiQueryRequestDto
    {
        public string Query { get; set; } = string.Empty;
    }

    public class AiQueryResponseDto
    {
        public string Answer { get; set; } = string.Empty;
        public string QueryType { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}