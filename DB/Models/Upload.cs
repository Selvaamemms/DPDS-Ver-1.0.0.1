using System;
using System.Collections.Generic;

namespace EfCoreWinFormsApp.DB.Models;

public partial class Upload
{
    public int UploadId { get; set; }

    public DateTime? UploadDateTime { get; set; }

    public int? ConfigId { get; set; }

    public string? Operator { get; set; }

    public virtual Configuration? Config { get; set; }
}
