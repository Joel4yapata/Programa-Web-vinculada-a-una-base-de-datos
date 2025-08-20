using System;
using System.Collections.Generic;

namespace PD3Object.Models;

public partial class SlotInventario
{
    public int IdInvSlot { get; set; }

    public string? InvSlotName { get; set; }

    public string? Descripción { get; set; }

    public virtual ICollection<Arma> Armas { get; set; } = new List<Arma>();
}
