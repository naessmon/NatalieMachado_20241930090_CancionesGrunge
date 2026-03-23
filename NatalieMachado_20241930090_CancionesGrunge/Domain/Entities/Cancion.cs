namespace NatalieMachado_20241930090_CancionesGrunge.Domain.Entities
{
    public class Cancion
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Artista { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Duracion { get; set; }
    }
}
