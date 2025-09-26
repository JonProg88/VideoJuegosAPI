namespace VideoJuegosAPI.Models
{
    public class VideoJuegos
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int AnioLanzamiento { get; set; }
        public string Genero { get; set; }
        public string Plataforma { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
