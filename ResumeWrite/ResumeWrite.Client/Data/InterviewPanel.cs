using System;
using System.Collections.Generic;

namespace ResumeWrite.Client.Data;

public partial class InterviewPanel
{
    public int InterviewPanelId { get; set; }

    public string? InterviewDescription { get; set; }

    public DateTime? InterviewFrom { get; set; }

    public DateTime? InterviewTo { get; set; }

    public string? ToListEmails { get; set; }

    public string? ToMessage { get; set; }

    public int? CompanyId { get; set; }

    public DateTime? CreatedOn { get; set; }
}
