using NatalieMachado_20241930090_CancionesGrunge.Domain.Interfaces;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Entities;

namespace NatalieMachado_20241930090_CancionesGrunge.Domain.Services
{
    public class CancionDomainService
    {
        private readonly ICancionRepository _repository;

        public CancionDomainService(ICancionRepository repository)
        {
            _repository = repository;
        }

        /// Valida que el título no esté vacío
        public bool ValidarTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("El título de la canción no puede estar vacío.");
            }
            if (titulo.Length < 3)
            {
                throw new ArgumentException("El título debe tener al menos 3 caracteres.");
            }
            return true;
        }

        /// Valida que el artista no esté vacío
        public bool ValidarArtista(string artista)
        {
            if (string.IsNullOrWhiteSpace(artista))
            {
                throw new ArgumentException("El artista no puede estar vacío.");
            }
            if (artista.Length < 2)
            {
                throw new ArgumentException("El artista debe tener al menos 2 caracteres.");
            }
            return true;
        }

        /// Valida el anio de lanzamiento
        public bool ValidarAnio(int anio)
        {
            int anioActual = DateTime.Now.Year;
            if (anio < 1900 || anio > anioActual)
            {
                throw new ArgumentException($"El año debe estar entre 1900 y {anioActual}.");
            }
            return true;
        }

        /// Valida la duración de la canción
        public bool ValidarDuracion(int duracion)
        {
            if (duracion <= 0)
            {
                throw new ArgumentException("La duración debe ser mayor a 0 segundos.");
            }
            if (duracion > 1200) 
            {
                throw new ArgumentException("La duración no puede exceder 20 minutos (1200 segundos).");
            }
            return true;
        }

        /// Valida todos los datos de una canción
        public bool ValidarCancion(Cancion cancion)
        {
            ValidarTitulo(cancion.Titulo);
            ValidarArtista(cancion.Artista);
            ValidarAnio(cancion.Anio);
            ValidarDuracion(cancion.Duracion);
            return true;
        }

        /// Verifica si una canción existe por Id
        public bool CancionExiste(int id)
        {
            return _repository.ObtenerPorId(id) != null;
        }
    }
}
