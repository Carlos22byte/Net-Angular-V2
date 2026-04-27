using API.Domain.Entities;

namespace API.Service.Dtos
{
    public interface IPeliculaService
    {
        Task<List<Pelicula>> GetAll();
        //buscar por nombre
        Task<List<Pelicula>> BuscarName(string name);
    }
}
