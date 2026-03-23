using NatalieMachado_20241930090_CancionesGrunge.Domain.Entities;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Interfaces;

namespace NatalieMachado_20241930090_CancionesGrunge.Infrastructure.Data
{
    public class CancionRepository : ICancionRepository
    {
        // Lista en memoria con 5 canciones populares de Grunge
        private static List<Cancion> _canciones = new List<Cancion>
        {
            new Cancion
            {
                Id = 1,
                Titulo = "Smells Like Teen Spirit",
                Artista = "Nirvana",
                Album = "Nevermind",
                Anio = 1991,
                Duracion = 301
            },
            new Cancion
            {
                Id = 2,
                Titulo = "Man in the Box",
                Artista = "Alice in Chains",
                Album = "Dirt",
                Anio = 1992,
                Duracion = 291
            },
            new Cancion
            {
                Id = 3,
                Titulo = "Black Hole Sun",
                Artista = "Soundgarden",
                Album = "Superunknown",
                Anio = 1994,
                Duracion = 296
            },
            new Cancion
            {
                Id = 4,
                Titulo = "Come As You Are",
                Artista = "Nirvana",
                Album = "Nevermind",
                Anio = 1991,
                Duracion = 219
            },
            new Cancion
            {
                Id = 5,
                Titulo = "Rooster",
                Artista = "Alice in Chains",
                Album = "Dirt",
                Anio = 1992,
                Duracion = 343
            }
        };
        
        /// Obtiene todas las canciones
        public List<Cancion> ObtenerTodas()
        {
            return _canciones.ToList();
        }

        
        /// Obtiene una canción por su Id
        public Cancion? ObtenerPorId(int id)
        {
            return _canciones.FirstOrDefault(c => c.Id == id);
        }

        
        /// Agrega una nueva canción a la lista
        public void Agregar(Cancion cancion)
        {
            if (cancion == null)
                throw new ArgumentNullException(nameof(cancion));

            _canciones.Add(cancion);
        }

        
        /// Actualiza una canción existente
        public void Actualizar(Cancion cancion)
        {
            if (cancion == null)
                throw new ArgumentNullException(nameof(cancion));

            var cancionExistente = ObtenerPorId(cancion.Id);
            if (cancionExistente == null)
                throw new KeyNotFoundException($"La canción con Id {cancion.Id} no existe.");

            cancionExistente.Titulo = cancion.Titulo;
            cancionExistente.Artista = cancion.Artista;
            cancionExistente.Album = cancion.Album;
            cancionExistente.Anio = cancion.Anio;
            cancionExistente.Duracion = cancion.Duracion;
        }

        
        /// Elimina una canción por su Id
        public void Eliminar(int id)
        {
            var cancion = ObtenerPorId(id);
            if (cancion == null)
                throw new KeyNotFoundException($"La canción con Id {id} no existe.");

            _canciones.Remove(cancion);
        }
    }
}
