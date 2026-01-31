using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Type
{
    public int TypeId { get; set; }

    public string Type1 { get; set; } = null!;

    public DateTime? CreateDateTime { get; set; }

    public virtual ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
