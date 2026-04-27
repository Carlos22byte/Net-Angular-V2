using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace API.Domain.Entities;

public partial class Pelicula
{
    [Key]
    public int IdPelicula { get; set; }

    public string? Nombre { get; set; }

    public int Duracion { get; set; }

    public bool Estado { get; set; }
    public virtual ICollection<PeliculaSalaCine> PeliculaSalaCines { get; set; } = new List<PeliculaSalaCine>();
}
