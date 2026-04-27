using System;
using System.Collections.Generic;

namespace API.Domain.Entities;

public partial class PeliculaSalaCine
{
    //primero idPeliculaSAlA
    public int IdPeliculaSala { get; set; }

    public int IdSalaCine { get; set; }

    public DateTime FechaPublicacion { get; set; }

    public DateTime FechaFin { get; set; }

    public int IdPelicula { get; set; }

    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;

    public virtual SalaCine IdSalaCineNavigation { get; set; } = null!;
}
