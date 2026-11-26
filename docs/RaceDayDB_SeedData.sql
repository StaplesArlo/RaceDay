
-- ============================================================
-- 2. EVENTS
-- EventType: 1 = Running, 2 = Cycling
-- ============================================================
INSERT INTO Events (OrganiserID, EventName, Description, EventDate, Location, Distance, EventType, BannerURL, CreatedDate)
VALUES 
    (1, 'Comrades Marathon', 'The ultimate human race.', '2026-06-14', 'Pietermaritzburg to Durban', '89km', 1, NULL, GETDATE()),
    (1, 'Cape Town Cycle Tour', 'The world''s largest timed cycle race.', '2026-03-08', 'Cape Town', '109km', 2, NULL, GETDATE()),
    (2, 'Soweto Marathon', 'Run through the heart of Soweto.', '2026-11-01', 'Soweto, Johannesburg', '42km', 1, NULL, GETDATE());

-- ============================================================
-- 3. CATEGORIES (Updated Age Ranges)
-- ============================================================
INSERT INTO Categories (EventID, CategoryName, Description, MaxParticipants)
VALUES 
    -- Comrades (Event 1)
    (1, 'Junior',       'Under 20',       2000),
    (1, 'Senior',       'Ages 20-39',     5000),
    (1, 'Veteran',      'Ages 40-49',     3000),
    (1, 'Master',       'Ages 50-59',     1500),
    (1, 'Grand Master', 'Ages 60+',        500),

    -- Cape Town Cycle Tour (Event 2)
    (2, 'Elite',        'Professional',    200),
    (2, 'Open',         'Amateur',        1000),
    (2, 'Junior',       'Under 18',        300),

    -- Soweto Marathon (Event 3)
    (3, 'Senior',       'Ages 20-39',     2000),
    (3, 'Veteran',      'Ages 40-49',     1000),
    (3, 'Master',       'Ages 50+',        500);

-- ============================================================
-- 4. ENROLMENTS
-- Status: 0 = Pending, 1 = Confirmed, 2 = Cancelled
-- ============================================================
INSERT INTO Enrolments (ParticipantID, EventID, CategoryID, EnrolmentDate, Status)
VALUES 
    (3, 1, 2, '2026-01-15 09:30:00', 1), -- Lerato in Comrades (Senior)
    (4, 1, 3, '2026-01-20 14:15:00', 1), -- James in Comrades (Veteran)
    (3, 3, 9, '2026-02-05 11:00:00', 0), -- Lerato in Soweto (Senior)
    (4, 2, 7, '2026-02-10 16:45:00', 1); -- James in Cape Town Cycle (Open)

-- ============================================================
-- 5. RESULTS & WEATHER
-- ============================================================
INSERT INTO Results (EnrolmentID, FinishTime, FinishingPosition)
VALUES 
    (1, '05:30:00',  47),
    (2, '06:15:00', 112),
    (4, '03:45:00',  28);

INSERT INTO WeatherInfo (EventID, Temperature, Conditions, WindSpeed)
VALUES 
    (1, 22.50, 'Sunny',         12.30),
    (2, 18.00, 'Cloudy',        25.00),
    (3, 26.75, 'Partly Cloudy',  8.40);

PRINT 'Fresh seed data inserted successfully.';
GO