using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Configuration
{
    public int ConfigId { get; set; }

    public string? ConfigName { get; set; }

    public int? MachineId { get; set; }

    public int? OffsetId { get; set; }

    public string? DownloadLocation { get; set; }

    public string? BackUpLocation { get; set; }

    public string? Com { get; set; }

    public int? BaudRate { get; set; }

    public string? Parity { get; set; }

    public int? DataBits { get; set; }

    public string? StopBits { get; set; }

    public string? SerialPortType { get; set; }

    public string? Version { get; set; }

    public virtual Machine? Machine { get; set; }

    public virtual Offset? Offset { get; set; }

    public virtual ICollection<Upload> Uploads { get; set; } = new List<Upload>();
}
