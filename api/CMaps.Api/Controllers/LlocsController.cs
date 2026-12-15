using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

// Ruta general "api/llocs": [controller] és el nom de la classe sense "Controller"
[Route("api/[controller]")]
[ApiController]
public class LlocsController(
    LlocService llocs, RessenyaService ressenyes, UsuariService usuaris) : ControllerBase
{
    // GET: api/llocs?idZona=3 &c erca=parc & tipus=PRAT & Vpagina=1 &  mida=20
    [HttpGet]
    public ActionResult<Pagina<LlocResumDTO>> Llistat(
        [FromQuery] int? idZona,
        [FromQuery] string? cerca,
        [FromQuery] TipusLloc? tipus,
        [FromQuery] int pagina = 1,
        [FromQuery] int mida = 20)
    {
        // El servei ja corregeix pagina i mida; ho fem igual aquí perquè la Pagina
        // que tornem digui els valors reals (mida 100 -> 50)
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        var resultat = llocs.Llistat(idZona, cerca, tipus, pagina, mida);
        return new Pagina<LlocResumDTO>(pagina, mida, resultat.Total,
            resultat.Elements.Select(Mapejador.ALlocResum).ToList());
    }

    // GET: api/llocs/5
    [HttpGet("{id}")]
    public ActionResult<LlocDetallDTO> Detall(int id)
    {
        try
        {
            var lloc = llocs.Detall(id);
            var mitjanes = llocs.PuntuacioMitjana(id);
            return Mapejador.ALlocDetall(lloc, mitjanes);
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // GET: api/llocs/5/ressenyes?ordre=millors&pagina=1 & mida=10
    // X-Usuari-Id és opcional als GET i mai dona error (al projecte omplirà elMeuVot)
    [HttpGet("{id}/ressenyes")]
    public ActionResult<Pagina<RessenyaDTO>> RessenyesDelLloc(
        int id,
        [FromQuery] string? ordre,
        [FromQuery] int pagina = 1,
        [FromQuery] int mida = 20,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari = null)
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        try
        {
            var resultat = ressenyes.DeLloc(id, ordre, pagina, mida);
            return new Pagina<RessenyaDTO>(pagina, mida, resultat.Total,
                resultat.Elements.Select(Mapejador.ARessenya).ToList());
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
    }

    // POST: api/llocs/5/ressenyes   (capçalera X-Usuari-Id obligatòria)
    [HttpPost("{id}/ressenyes")]
    public ActionResult<RessenyaDTO> Afegir(int id,
        RessenyaCreateDTO dto,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari)
    {
        // Si el DTO no és vàlid ([Range]...), aquest codi NI S'EXECUTA:[ApiController] respon un 400 amb el camp "errors" automàticament.
        if (idUsuari == null || !usuaris.Existeix(idUsuari.Value))
            return Problem("Cal la capçalera X-Usuari-Id amb un usuari existent",
                statusCode: 401);

        try
        {
            Ressenya r = ressenyes.Afegir(id, idUsuari.Value, new Ressenya
            {
                Neteja = dto.Neteja, Olor = dto.Olor,
                Privacitat = dto.Privacitat, Comentari = dto.Comentari
            });
            return StatusCode(201, Mapejador.ARessenya(r));
        }
        catch (NoTrobatException e) { return Problem(e.Message, statusCode: 404); }
        catch (ProhibitException e) { return Problem(e.Message, statusCode: 403); }
        catch (ConflicteException e) { return Problem(e.Message, statusCode: 409); }
        catch (DadesInvalidesException e) { return Problem(e.Message, statusCode: 400); }
    }
}