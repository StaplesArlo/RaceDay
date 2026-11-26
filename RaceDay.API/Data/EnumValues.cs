namespace RaceDay.API.Data
{
    public enum UserRole
    {
        Organiser = 1,
        Participant = 2
    }

    public enum EventType
    {
        Running = 1,
        Cycling = 2,
        Swimming = 3,
        Triathlon = 4,
        Duathlon = 5,
        AdventureRace = 6,
        ObstacleCourse = 7,
        Marathon = 8,
        HalfMarathon = 9,
        UltraMarathon = 10,
        RelayRace = 11,
        TrailRunning = 12,
        CrossCountry = 13,
        TrackAndField = 14,
        RoadRace = 15,
        Festival = 16,
        FunRun = 17,
        CharityRun = 18,
        VirtualRace = 19,
        Walk = 20
    }

    public enum EnrolmentStatus
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3,
        Completed = 4
    }
}