using System;
using System.Collections.Generic;

namespace PD3Object.Models;

public partial class TipoDisparo
{
    public int IdTipoDisparo { get; set; }

    public string? NombreTipoDisparo { get; set; }

    public string? Descripción { get; set; }

    public virtual ICollection<Arma> Armas { get; set; } = new List<Arma>();
}
