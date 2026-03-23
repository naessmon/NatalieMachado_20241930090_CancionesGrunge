using NatalieMachado_20241930090_CancionesGrunge.Application.DTOs;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Entities;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Interfaces;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Services;

namespace NatalieMachado_20241930090_CancionesGrunge.Application.Services
{
    public class CancionService
    {
        private readonly ICancionRepository _repository;
        private readonly CancionDomainService _domainService;

        public CancionService(ICancionRepository repository, CancionDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        /// Obtiene todas las canciones
        public List<CancionDto> ObtenerTodas()
        {
            var canciones = _repository.ObtenerTodas();
            return canciones.Select(c => MapearADto(c)).ToList();
        }

        /// Obtiene una canción por su Id
        public CancionDto? ObtenerPorId(int id)
        {
            var cancion = _repository.ObtenerPorId(id);
            return cancion != null ? MapearADto(cancion) : null;
        }

        /// Agrega una nueva canción
        public CancionDto Agregar(CancionDto cancionDto)
        {
            var cancion = new Cancion
            {
                Titulo = cancionDto.Titulo,
                Artista = cancionDto.Artista,
                Album = cancionDto.Album,
                Anio = cancionDto.Anio,
                Duracion = cancionDto.Duracion
            };

            // Validar antes de agregar
            _domainService.ValidarCancion(cancion);

            // Asignar un nuevo Id
            var todasLasCanciones = _repository.ObtenerTodas();
            cancion.Id = todasLasCanciones.Count > 0 ? todasLasCanciones.Max(c => c.Id) + 1 : 1;

            _repository.Agregar(cancion);
            return MapearADto(cancion);
        }

        /// Actualiza una canción existente
        public CancionDto Actualizar(int id, CancionDto cancionDto)
        {
            var cancionExistente = _repository.ObtenerPorId(id);
            if (cancionExistente == null)
            {
                throw new KeyNotFoundException($"La canción con Id {id} no existe.");
            }

            var cancionActualizada = new Cancion
            {
                Id = id,
                Titulo = cancionDto.Titulo,
                Artista = cancionDto.Artista,
                Album = cancionDto.Album,
                Anio = cancionDto.Anio,
                Duracion = cancionDto.Duracion
            };

            // Validar antes de actualizar
            _domainService.ValidarCancion(cancionActualizada);

            _repository.Actualizar(cancionActualizada);
            return MapearADto(cancionActualizada);
        }

        /// Elimina una canción por su Id
        public void Eliminar(int id)
        {
            if (!_domainService.CancionExiste(id))
            {
                throw new KeyNotFoundException($"La canción con Id {id} no existe.");
            }

            _repository.Eliminar(id);
        }

        /// Mapea una entidad Cancion a CancionDto
        private CancionDto MapearADto(Cancion cancion)
        {
            return new CancionDto
            {
                Id = cancion.Id,
                Titulo = cancion.Titulo,
                Artista = cancion.Artista,
                Album = cancion.Album,
                Anio = cancion.Anio,
                Duracion = cancion.Duracion
            };
        }
    }
}
