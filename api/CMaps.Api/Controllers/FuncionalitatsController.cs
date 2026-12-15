using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FuncionalitatsController : ControllerBase
{
    // GET: api/funcionalitats
    // Objecte fix, tot a false
    [HttpGet]
    public IActionResult Funcionalitats() =>
        Ok(new { zones = false, vots = false, denuncies = false, geo = false, auth = false });
}