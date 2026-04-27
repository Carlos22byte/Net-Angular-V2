using API.Domain.Entities;
using API.Repository.Context;
using API.Repository.Intefaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
namespace API.Repository.Repository
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly CineDbContext _context;

        public PeliculaRepository(CineDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pelicula>> BuscarName(string nombre)
        {

            //return await _context.Peliculas.Where(p => p.Estado).ToListAsync();
            return await _context.Peliculas.Where(p => p.Nombre !=null && p.Nombre.Contains(nombre) && p.Estado)
                .ToListAsync();
        }

        public async Task Add(Pelicula pelicula)
        {
             await _context.Peliculas.AddAsync(pelicula);
             await _context.SaveChangesAsync();
        }

        public async Task<List<Pelicula>> GetAll()
        {
            return await _context.Peliculas.Where(p => p.Estado).ToListAsync();
        }
    }
}
