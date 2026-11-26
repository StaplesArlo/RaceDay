#nullable disable
using RaceDay.API.Data;
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class Enrolment
{
    public int EnrolmentID { get; set; }

    public int ParticipantID { get; set; }

    public int EventID { get; set; }

    public int CategoryID { get; set; }

    public DateTime EnrolmentDate { get; set; }

    public EnrolmentStatus Status { get; set; }

    public virtual Category Category { get; set; }

    public virtual Event Event { get; set; }

    public virtual User Participant { get; set; }

    public virtual Result Result { get; set; }
}