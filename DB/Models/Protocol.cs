using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Protocol
{
    public int ProtocolId { get; set; }

    public string ProtocolName { get; set; } = null!;

    public DateTime? CreateDateTime { get; set; }

    public virtual ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
