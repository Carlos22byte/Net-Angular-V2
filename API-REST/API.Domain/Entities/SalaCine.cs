using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace API.Domain.Entities;

public partial class SalaCine
{
    //[Key]
    public int IdSala { get; set; }

    public string? Nombre { get; set; }

    public int Estado { get; set; }

    public virtual ICollection<PeliculaSalaCine> PeliculaSalaCines { get; set; } = new List<PeliculaSalaCine>();
}
