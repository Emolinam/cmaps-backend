using CMaps.Data.Entitats;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ZonesController(ZonaService zones) : ControllerBase
{
    // GET: api/zones
    // MODEL (no DTO): el JSON són les columnes i és una llista.
    // Cada zona arrel surt amb les seves subzones (lazy loading, tot l'arbre).
    [HttpGet]
    public ActionResult<List<Zona>> Arrels() => zones.Arrels();
}