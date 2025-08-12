using System;
using System.Collections.Generic;

namespace ResumeWrite.Client.Data;

public partial class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Address { get; set; }

    public string? EmailSmtp { get; set; }

    public string? EmailUname { get; set; }

    public string? EmailPasswd { get; set; }

    public DateTime Created { get; set; }
}
