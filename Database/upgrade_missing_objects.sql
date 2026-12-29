-- Run once on an existing DVLD database that was created before the retake test fix.
USE [DVLD];
GO
IF COL_LENGTH('dbo.TestAppointments', 'RetakeTestApplicationID') IS NULL
    ALTER TABLE dbo.TestAppointments ADD RetakeTestApplicationID int NULL;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationTypes WHERE ApplicationTypeID = 7)
BEGIN
    SET IDENTITY_INSERT dbo.ApplicationTypes ON;
    INSERT dbo.ApplicationTypes (ApplicationTypeID, ApplicationTypeTitle, ApplicationFees)
    VALUES (7, N'Retake Test', 5);
    SET IDENTITY_INSERT dbo.ApplicationTypes OFF;
END
GO
IF OBJECT_ID('dbo.detainedLicenses_View', 'V') IS NULL
    EXEC('CREATE VIEW dbo.detainedLicenses_View
AS
SELECT d.DetainID, d.LicenseID, d.DetainDate, d.IsReleased, d.FineFees, d.ReleaseDate, p.NationalNo,
       p.FirstName + '' '' + p.SecondName + '' '' + ISNULL(p.ThirdName, '''') + '' '' + p.LastName AS FullName,
       d.ReleaseApplicationID
FROM dbo.DetainedLicenses d
     INNER JOIN dbo.Licenses l ON d.LicenseID = l.LicenseID
     INNER JOIN dbo.Drivers dr ON l.DriverID = dr.DriverID
     INNER JOIN dbo.People p ON dr.PersonID = p.PersonID');
GO
