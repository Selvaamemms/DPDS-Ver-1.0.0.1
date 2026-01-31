using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Offset
{
    public int OffsetId { get; set; }

    public double? OffsetX { get; set; }

    public double? OffsetY { get; set; }

    public double? OffsetZ { get; set; }

    public int? MachineId { get; set; }

    public virtual ICollection<Configuration> Configurations { get; set; } = new List<Configuration>();

    public virtual Machine? Machine { get; set; }
}
