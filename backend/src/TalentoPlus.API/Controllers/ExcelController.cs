using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ExcelController : ControllerBase
{
    [HttpPost("import")]
    public IActionResult Import([FromForm] IFormFile file)
    {
        return Ok(new { Message = "Excel importado (simulado)" });
    }
}