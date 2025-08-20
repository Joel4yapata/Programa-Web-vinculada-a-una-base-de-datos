using System;
using System.Collections.Generic;

namespace PD3Object.Models;

public partial class TipoArma
{
    public int IdTipoArma { get; set; }

    public string? NombreTipoArma { get; set; }

    public virtual ICollection<Arma> Armas { get; set; } = new List<Arma>();
}
