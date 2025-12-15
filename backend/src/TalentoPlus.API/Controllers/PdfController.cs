using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PdfController : ControllerBase
{
    [HttpGet("empleado/{id}")]
    public IActionResult GeneratePdf(int id)
    {
        return File(new byte[0], "application/pdf", "hoja_vida.pdf");
    }
}