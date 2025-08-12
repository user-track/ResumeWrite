using System;
using System.Collections.Generic;

namespace ResumeWrite.Client.Data;

public partial class Resume
{
    public int ResumeId { get; set; }

    public int InterviewPanelId { get; set; }

    public int SrNo { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateTime Dob { get; set; }

    public int Experience { get; set; }

    public int Ratings { get; set; }

    public DateTime InterviewTime { get; set; }

    public DateTime Created { get; set; }
}
