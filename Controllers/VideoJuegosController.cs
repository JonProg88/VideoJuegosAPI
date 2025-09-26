using Microsoft.AspNetCore.Mvc;
using VideoJuegosAPI.Bussiness.Interfaces;
using VideoJuegosAPI.Models;

namespace VideoJuegosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoJuegosController : Controller
    {
        private readonly IVideoJuegos _videogame;

        public VideoJuegosController(IVideoJuegos videos)
        {
            _videogame = videos;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos() 
        {
            var lista = await _videogame.ObtenerTodos();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerIndividual(int id)
        {
            var obtenerId = await _videogame.ObtenerPorId(id);
            if (obtenerId == null) return NotFound();
            return Ok(obtenerId);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(VideoJuegos juegos)
        {
            await _videogame.Crear(juegos);
            return Ok(new {mensaje = "Videjuego regisrado correctamente" });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(VideoJuegos juegos)
        {
            await _videogame.Actualizar(juegos);
            return Ok(new {mensaje ="El videjuego fue actualizado correctamente"});
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            await _videogame.Eliminar(id);
            return Ok(new { mensaje = "Videjuegos eliminado" });
        }
    }
}
