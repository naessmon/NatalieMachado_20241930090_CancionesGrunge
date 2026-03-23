using NatalieMachado_20241930090_CancionesGrunge.Domain.Entities;

namespace NatalieMachado_20241930090_CancionesGrunge.Domain.Interfaces
{
    public interface ICancionRepository
    {
        List<Cancion> ObtenerTodas();
        Cancion? ObtenerPorId(int id);
        void Agregar(Cancion cancion);
        void Actualizar(Cancion cancion);
        void Eliminar(int id);
    }
}
