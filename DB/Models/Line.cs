using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Line
{
    public uint LineId { get; set; }

    public string LineName { get; set; } = null!;

    public int? Xloc { get; set; }

    public int? Yloc { get; set; }

    public DateTime CreateDateTime { get; set; }

    public virtual ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
