using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Model
{
    public int ModelId { get; set; }

    public string Model1 { get; set; } = null!;

    public DateTime? CreateDateTime { get; set; }

    public virtual ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
