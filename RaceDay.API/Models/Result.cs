#nullable disable
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class Result
{
    public int ResultID { get; set; }

    public int EnrolmentID { get; set; }

    public TimeOnly FinishTime { get; set; }

    public int FinishingPosition { get; set; }

    public virtual Enrolment Enrolment { get; set; }
}