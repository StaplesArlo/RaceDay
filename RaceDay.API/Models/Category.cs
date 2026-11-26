#nullable disable
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class Category
{
    public int CategoryID { get; set; }

    public int EventID { get; set; }

    public string CategoryName { get; set; }

    public string Description { get; set; }

    public int? MaxParticipants { get; set; }

    public virtual ICollection<Enrolment> Enrolments { get; set; } = new List<Enrolment>();

    public virtual Event Event { get; set; }
}