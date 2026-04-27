using API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace API.Repository.Intefaces
{
    public interface IPeliculaRepository
    {
        Task<List<Pelicula>> GetAll();
        Task Add(Pelicula pelicula);
        Task<List<Pelicula>> BuscarName(string name);
    }
}
