using API.Domain.Entities;
using API.Repository.Intefaces;
using API.Service.Dtos;

namespace API.Service.Service
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IPeliculaRepository _repo;
        private char nombre;

        public PeliculaService(IPeliculaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Pelicula>> GetAll()
        {
            return await _repo.GetAll();
        }

        //buscar por nombre Tambien conecta IPELICULASERVICE
        public async Task<List<Pelicula>> BuscarName(string name)
        {
            //var lista = await _repo.GetAll();
            //return lista.Where(p => p.Nombre.Contains(nombre)).ToList();
            return await _repo.BuscarName(name);
        }
    }
}
