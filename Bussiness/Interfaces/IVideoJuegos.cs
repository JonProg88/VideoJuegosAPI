using VideoJuegosAPI.Models;

namespace VideoJuegosAPI.Bussiness.Interfaces
{
    public interface IVideoJuegos
    {
        Task<IEnumerable<VideoJuegos>> ObtenerTodos();
        Task<VideoJuegos> ObtenerPorId(int Id);
        Task Crear(VideoJuegos juegos);
        Task Actualizar(VideoJuegos juegos);
        Task Eliminar(int Id);
    }
}
