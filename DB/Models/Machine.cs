using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Machine
{
    public int MachineId { get; set; }

    public string MachineName { get; set; } = null!;

    public int? Xloc { get; set; }

    public int? Yloc { get; set; }

    public uint LineId { get; set; }

    public DateTime? CreateDateTime { get; set; }

    public int? ModelId { get; set; }

    public int? TypeId { get; set; }

    public int? ProtocolId { get; set; }

    public virtual ICollection<Configuration> Configurations { get; set; } = new List<Configuration>();

    public virtual Line Line { get; set; } = null!;

    public virtual Model? Model { get; set; }

    public virtual ICollection<Offset> Offsets { get; set; } = new List<Offset>();

    public virtual Type? Type { get; set; }

    public virtual Protocol? Protocol { get; set; }
}
