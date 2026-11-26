USE RaceDayDB;
GO

-- Delete data in the correct order (children first)
DELETE FROM Results;
DELETE FROM Enrolments;
DELETE FROM WeatherInfo;
DELETE FROM Categories;
DELETE FROM Events;

-- Reset the Identity seeds so the next ID is 1
DBCC CHECKIDENT ('Results', RESEED, 0);
DBCC CHECKIDENT ('Enrolments', RESEED, 0);
DBCC CHECKIDENT ('WeatherInfo', RESEED, 0);
DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Events', RESEED, 0);

PRINT 'Database cleared and IDs reset.';
GO

USE RaceDayDB;
GO

