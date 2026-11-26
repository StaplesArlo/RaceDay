#nullable disable
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class WeatherInfo
{
    public int WeatherID { get; set; }

    public int EventID { get; set; }

    public decimal? Temperature { get; set; }

    public string Conditions { get; set; }

    public decimal? WindSpeed { get; set; }

    public virtual Event Event { get; set; }
}