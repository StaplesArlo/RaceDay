
-- ============================================================
-- 0. CREATE DATABASE
-- ============================================================

CREATE DATABASE RaceDayDB;
GO

USE RaceDayDB;
GO

-- ============================================================
-- 1. USERS
-- Stores all system users (Organisers and Participants).
-- Role: 1 = Organiser, 2 = Participant
-- ============================================================
CREATE TABLE Users (
    UserID          INT             IDENTITY(1,1)   NOT NULL,
    FirstName       NVARCHAR(50)                    NOT NULL,
    LastName        NVARCHAR(50)                    NOT NULL,
    Email           NVARCHAR(100)                   NOT NULL,
    PasswordHash    NVARCHAR(255)                   NOT NULL,
    Role            INT                             NOT NULL,
    PhoneNumber     NVARCHAR(15)                    NULL,
    DateRegistered  DATETIME                        NOT NULL    CONSTRAINT DF_Users_DateRegistered DEFAULT GETDATE(),
    ProfileURL      NVARCHAR(500)                   NULL,

    CONSTRAINT PK_Users PRIMARY KEY (UserID),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN (1, 2))
);
GO

-- ============================================================
-- 2. EVENTS
-- Events created by Organisers.
-- EventType: 1 = Run, 2 = Walk, 3 = Cycle
-- ============================================================
CREATE TABLE Events (
    EventID         INT             IDENTITY(1,1)   NOT NULL,
    OrganiserID     INT                             NOT NULL,
    EventName       NVARCHAR(100)                   NOT NULL,
    Description     NVARCHAR(250)                   NULL,
    EventDate       DATE                            NOT NULL,
    Location        NVARCHAR(200)                   NOT NULL,
    Distance        NVARCHAR(50)                    NOT NULL,
    EventType       INT                             NOT NULL,
    BannerURL       NVARCHAR(500)                   NULL,
    CreatedDate     DATETIME                        NOT NULL    CONSTRAINT DF_Events_CreatedDate DEFAULT GETDATE(),

    CONSTRAINT PK_Events PRIMARY KEY (EventID),
    CONSTRAINT FK_Events_Users FOREIGN KEY (OrganiserID)
        REFERENCES Users(UserID),
    CONSTRAINT CK_Events_EventType CHECK (EventType IN (1, 2, 3))
);
GO

-- ============================================================
-- 3. CATEGORIES
-- Age or distance categories defined per event.
-- ============================================================
CREATE TABLE Categories (
    CategoryID      INT             IDENTITY(1,1)   NOT NULL,
    EventID         INT                             NOT NULL,
    CategoryName    NVARCHAR(50)                    NOT NULL,
    Description     NVARCHAR(200)                   NULL,
    MaxParticipants INT                             NULL,

    CONSTRAINT PK_Categories PRIMARY KEY (CategoryID),
    CONSTRAINT FK_Categories_Events FOREIGN KEY (EventID)
        REFERENCES Events(EventID) ON DELETE CASCADE
);
GO

-- ============================================================
-- 4. ENROLMENTS
-- Links Participants to Events and Categories.
-- Status: 'Pending', 'Confirmed', 'Cancelled'
-- ============================================================
CREATE TABLE Enrolments (
    EnrolmentID     INT             IDENTITY(1,1)   NOT NULL,
    ParticipantID   INT                             NOT NULL,
    EventID         INT                             NOT NULL,
    CategoryID      INT                             NOT NULL,
    EnrolmentDate   DATETIME                        NOT NULL    CONSTRAINT DF_Enrolments_Date DEFAULT GETDATE(),
    Status          NVARCHAR(20)                    NOT NULL    CONSTRAINT DF_Enrolments_Status DEFAULT 'Pending',

    CONSTRAINT PK_Enrolments PRIMARY KEY (EnrolmentID),
    CONSTRAINT FK_Enrolments_Users FOREIGN KEY (ParticipantID)
        REFERENCES Users(UserID),
    CONSTRAINT FK_Enrolments_Events FOREIGN KEY (EventID)
        REFERENCES Events(EventID),
    CONSTRAINT FK_Enrolments_Categories FOREIGN KEY (CategoryID)
        REFERENCES Categories(CategoryID),
    CONSTRAINT CK_Enrolments_Status CHECK (Status IN ('Pending', 'Confirmed', 'Cancelled')),
    CONSTRAINT UQ_Enrolments_Participant_Event UNIQUE (ParticipantID, EventID)
);
GO

-- ============================================================
-- 5. RESULTS
-- Finish times and positions captured after an event.
-- One-to-one with Enrolments (EnrolmentID is UNIQUE).
-- ============================================================
CREATE TABLE Results (
    ResultID            INT         IDENTITY(1,1)   NOT NULL,
    EnrolmentID         INT                         NOT NULL,
    FinishTime          TIME                        NOT NULL,
    FinishingPosition   INT                         NOT NULL,

    CONSTRAINT PK_Results PRIMARY KEY (ResultID),
    CONSTRAINT FK_Results_Enrolments FOREIGN KEY (EnrolmentID)
        REFERENCES Enrolments(EnrolmentID) ON DELETE CASCADE,
    CONSTRAINT UQ_Results_Enrolment UNIQUE (EnrolmentID),
    CONSTRAINT CK_Results_Position CHECK (FinishingPosition > 0)
);
GO

-- ============================================================
-- 6. WEATHERINFO
-- Weather recorded per event (supports "live weather" feature).
-- ============================================================
CREATE TABLE WeatherInfo (
    WeatherID       INT             IDENTITY(1,1)   NOT NULL,
    EventID         INT                             NOT NULL,
    Temperature     DECIMAL(5,2)                    NULL,
    Conditions      NVARCHAR(100)                   NULL,
    WindSpeed       DECIMAL(5,2)                    NULL,

    CONSTRAINT PK_WeatherInfo PRIMARY KEY (WeatherID),
    CONSTRAINT FK_WeatherInfo_Events FOREIGN KEY (EventID)
        REFERENCES Events(EventID) ON DELETE CASCADE
);
GO

PRINT '============================================================';
PRINT 'All tables created successfully.';
PRINT '============================================================';
GO

-- ============================================================
-- SEED DATA
-- ============================================================

-- ------------------------------------------------------------
-- USERS (2 Organisers, 2 Participants)
-- PasswordHash represents a hashed password ("Password123").
-- Real hashes will be generated in Part 2 using BCrypt.
-- ------------------------------------------------------------
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserID, FirstName, LastName, Email, PasswordHash, Role, PhoneNumber, ProfileURL)
VALUES
    (1, 'Thabo',  'Mokoena',         'thabo@raceday.co.za',   '$2a$11$placeholderHash001', 1, '0821234567', NULL),
    (2, 'Sarah',  'van der Merwe',   'sarah@raceday.co.za',   '$2a$11$placeholderHash002', 1, '0837654321', NULL),
    (3, 'Lerato', 'Dlamini',         'lerato@gmail.com',      '$2a$11$placeholderHash003', 2, '0841112222', NULL),
    (4, 'James',  'Smith',           'james@gmail.com',       '$2a$11$placeholderHash004', 2, '0853334444', NULL);
SET IDENTITY_INSERT Users OFF;
GO

-- ------------------------------------------------------------
-- EVENTS (3 events created by the two Organisers)
-- EventType: 1 = Run, 2 = Walk, 3 = Cycle
-- ------------------------------------------------------------
SET IDENTITY_INSERT Events ON;
INSERT INTO Events (EventID, OrganiserID, EventName, Description, EventDate, Location, Distance, EventType, BannerURL)
VALUES
    (1, 1, 'Comrades Marathon',
        'The ultimate human race - an ultra-marathon between Pietermaritzburg and Durban.',
        '2026-06-14', 'Pietermaritzburg to Durban', '89km', 1, NULL),
    (2, 1, 'Cape Town Cycle Tour',
        'The world''s largest timed cycle race around the Cape Peninsula.',
        '2026-03-08', 'Cape Town', '109km', 3, NULL),
    (3, 2, 'Soweto Marathon',
        'Run through the heart of Soweto in South Africa''s most iconic township marathon.',
        '2026-11-01', 'Soweto, Johannesburg', '42km', 1, NULL);
SET IDENTITY_INSERT Events OFF;
GO

-- ------------------------------------------------------------
-- CATEGORIES (per event)
-- ------------------------------------------------------------
SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (CategoryID, EventID, CategoryName, Description, MaxParticipants)
VALUES
    -- Comrades Marathon categories
    (1, 1, 'Senior',  'Ages 20-39',           5000),
    (2, 1, 'Veteran', 'Ages 40-49',           3000),
    (3, 1, 'Master',  'Ages 50 and above',    2000),
    -- Cape Town Cycle Tour categories
    (4, 2, 'Elite',   'Professional cyclists', 200),
    (5, 2, 'Open',    'Amateur cyclists',      1000),
    -- Soweto Marathon categories
    (6, 3, 'Senior',  'Ages 20-39',           2000),
    (7, 3, 'Junior',  'Under 20',              500);
SET IDENTITY_INSERT Categories OFF;
GO

-- ------------------------------------------------------------
-- ENROLMENTS (Participants entering events)
-- Status: 'Pending', 'Confirmed', 'Cancelled'
-- ------------------------------------------------------------
SET IDENTITY_INSERT Enrolments ON;
INSERT INTO Enrolments (EnrolmentID, ParticipantID, EventID, CategoryID, EnrolmentDate, Status)
VALUES
    (1, 3, 1, 1, '2026-01-15 09:30:00', 'Confirmed'),
    (2, 4, 1, 2, '2026-01-20 14:15:00', 'Confirmed'),
    (3, 3, 3, 6, '2026-02-05 11:00:00', 'Pending'),
    (4, 4, 2, 5, '2026-02-10 16:45:00', 'Confirmed');
SET IDENTITY_INSERT Enrolments OFF;
GO

-- ------------------------------------------------------------
-- RESULTS (finish times for completed events)
-- Only for enrolments where the event has concluded.
-- ------------------------------------------------------------
SET IDENTITY_INSERT Results ON;
INSERT INTO Results (ResultID, EnrolmentID, FinishTime, FinishingPosition)
VALUES
    (1, 1, '05:30:00',  47),
    (2, 2, '06:15:00', 112),
    (3, 4, '03:45:00',  28);
SET IDENTITY_INSERT Results OFF;
GO

-- ------------------------------------------------------------
-- WEATHERINFO (recorded weather per event)
-- ------------------------------------------------------------
SET IDENTITY_INSERT WeatherInfo ON;
INSERT INTO WeatherInfo (WeatherID, EventID, Temperature, Conditions, WindSpeed)
VALUES
    (1, 1, 22.50, 'Sunny',        12.30),
    (2, 2, 18.00, 'Cloudy',       25.00),
    (3, 3, 26.75, 'Partly Cloudy', 8.40);
SET IDENTITY_INSERT WeatherInfo OFF;
GO

PRINT '============================================================';
PRINT 'Seed data inserted successfully.';
PRINT '============================================================';
GO

-- ============================================================
-- VERIFICATION QUERIES
-- Run these to confirm the database was created correctly.
-- ============================================================
PRINT '';
PRINT '--- VERIFICATION ---';
PRINT '';

SELECT 'Users'         AS TableName, COUNT(*) AS Rows FROM Users
UNION ALL
SELECT 'Events',        COUNT(*) FROM Events
UNION ALL
SELECT 'Categories',    COUNT(*) FROM Categories
UNION ALL
SELECT 'Enrolments',    COUNT(*) FROM Enrolments
UNION ALL
SELECT 'Results',       COUNT(*) FROM Results
UNION ALL
SELECT 'WeatherInfo',   COUNT(*) FROM WeatherInfo;
GO

PRINT '';
PRINT '============================================================';
PRINT 'RaceDayDB setup complete.';
PRINT '============================================================';
GO