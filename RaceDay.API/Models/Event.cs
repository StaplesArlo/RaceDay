#nullable disable
using RaceDay.API.Data;
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class Event
{
    public int EventID { get; set; }

    public int OrganiserID { get; set; }

    public string EventName { get; set; }

    public string Description { get; set; }

    public DateOnly EventDate { get; set; }

    public string Location { get; set; }

    public string Distance { get; set; }

    public EventType EventType { get; set; }

    public string BannerURL { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<Category> Categories { get; set; } = [];

    public virtual ICollection<Enrolment> Enrolments { get; set; } = [];

    public virtual User Organiser { get; set; }

    public virtual ICollection<WeatherInfo> WeatherInfos { get; set; } = [];
}