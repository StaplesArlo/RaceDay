#nullable disable
using RaceDay.API.Data;
using System;
using System.Collections.Generic;

namespace RaceDay.API.Models;

public partial class User
{
    public int UserID { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public UserRole Role { get; set; }

    public string PhoneNumber { get; set; }

    public DateTime DateRegistered { get; set; }

    public string ProfileURL { get; set; }

    public virtual ICollection<Enrolment> Enrolments { get; set; } = [];

    public virtual ICollection<Event> Events { get; set; } = [];
}