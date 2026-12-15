using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuarisController(UsuariService usuaris) : ControllerBase
{
    // GET: api/usuaris
    // DTO: amaga l'email i porta els comptatges
    [HttpGet]
    public ActionResult<List<UsuariDTO>> Llistat() =>
        usuaris.Llistat().Select(Mapejador.AUsuariResum).ToList();
}