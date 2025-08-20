using System;
using System.Collections.Generic;

namespace PD3Object.Models;

public partial class Arma
{
    public int IdArma { get; set; }

    public float? Precio { get; set; }

    public int? IdTipoArma { get; set; }

    public string? NombreArma { get; set; }

    public double? DamageMax { get; set; }

    public double? DamageMin { get; set; }

    public int? DisparoRatio { get; set; }

    public int? Recamara { get; set; }

    public int? MaxAmmo { get; set; }

    public int? IdTipoDisparo { get; set; }

    public int? IdInvSlot { get; set; }

    public string? Availability { get; set; }

    public DateOnly? FechaAdded { get; set; }

    public int? MaxLevel { get; set; }

    public virtual SlotInventario? IdInvSlotNavigation { get; set; }

    public virtual TipoArma? IdTipoArmaNavigation { get; set; }

    public virtual TipoDisparo? IdTipoDisparoNavigation { get; set; }
}
