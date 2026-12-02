-- Seed-data för Bookings: 6 maskiner, 9 tjänster och 15 bokningar.
-- Körs automatiskt när Bookings.Api startar, men bara om bokningar, maskiner och tjänster är tomma.
-- Kund- och faktura-id:n är samma som i Invoices-seeden, så avslutade bokningar pekar på riktiga fakturor.
-- Anställda hämtas från SoK_Employees via anställningsnummer och förnamn från Employees-seeden.
-- Starta därför Employees.Api före Bookings.Api. Finns inga anställda blir alla tjänster lediga.

SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM Bookings) OR EXISTS (SELECT 1 FROM Machines) OR EXISTS (SELECT 1 FROM BusinessServices)
BEGIN
    PRINT N'Det finns redan bokningar, maskiner eller tjänster i databasen. Seed körs inte.';
    RETURN;
END

-- ===== FASTA ID:N =====

-- Kunder (samma som Invoices-seeden)
DECLARE @Kund1 UNIQUEIDENTIFIER = 'F1AC15A9-34A4-4BF2-8A41-3633838A8D0F'; -- Bygg & Betong AB (företag)
DECLARE @Kund2 UNIQUEIDENTIFIER = 'CCDC75F4-BC2E-401A-9C0A-8FEBCE865CAA'; -- Grävtjänst Väst AB (företag)
DECLARE @Kund3 UNIQUEIDENTIFIER = '629B5CB1-C2A1-473F-AC27-3600BA4D09D7'; -- Anna Svensson (privatperson)
DECLARE @Kund4 UNIQUEIDENTIFIER = '57F8CDA3-0B56-4892-AC11-6A85AA763A24'; -- Erik Johansson (privatperson)

-- Fakturor (samma som Invoices-seeden)
DECLARE @Faktura1 UNIQUEIDENTIFIER = '6085396A-05BA-4ED0-A6CF-016A1C0F0339';
DECLARE @Faktura2 UNIQUEIDENTIFIER = 'C12ECBA0-2B5D-4597-866B-F9B9EFE2E899';
DECLARE @Faktura3 UNIQUEIDENTIFIER = 'F85CBE55-BA98-418D-9CA4-4729E7E7A99C';
DECLARE @Faktura4 UNIQUEIDENTIFIER = '4501CAB1-29DC-4522-ACF6-120CB30D86E8';
DECLARE @Faktura5 UNIQUEIDENTIFIER = '74B0A028-18D8-4703-9699-06ADF01D045A';
DECLARE @Faktura6 UNIQUEIDENTIFIER = '24E636D9-700D-4152-9664-812FE4817D5C';
DECLARE @Faktura7 UNIQUEIDENTIFIER = '25EA97D4-9CE1-4586-AFB9-8D7BBD022CDB';

-- Maskiner
DECLARE @Gravmaskin  UNIQUEIDENTIFIER = '32D5AAB2-AD6C-47C8-A4AF-7C0CF2648146';
DECLARE @Hjullastare UNIQUEIDENTIFIER = 'E417B9BE-B456-4746-BAB4-FA66A32EEC61';
DECLARE @Minigravare UNIQUEIDENTIFIER = 'CBFA951D-BB50-4E41-8781-8319FA95CA30';
DECLARE @Mobilkran   UNIQUEIDENTIFIER = '3EE6D28F-E37A-48B4-A77A-0D0665ABDA84';
DECLARE @Dumper      UNIQUEIDENTIFIER = 'F472DDF6-97A4-41B5-902C-226C5BF1B58C';
DECLARE @Truck       UNIQUEIDENTIFIER = '5261F506-4939-448B-A781-35FC4E23DA75';

-- Tjänster
DECLARE @Rivning       UNIQUEIDENTIFIER = '82E1E758-05AE-46EF-8453-22B2A56FDFC3';
DECLARE @Gravning      UNIQUEIDENTIFIER = 'C5F14FA9-9E98-425C-A1F1-64D0EF604699';
DECLARE @Byggnation    UNIQUEIDENTIFIER = '8605C6A9-E94D-4BA6-8124-FEBEE344F375';
DECLARE @Kranlyft      UNIQUEIDENTIFIER = '156F5243-DFE4-41A2-B7ED-E73B70A4E3FE';
DECLARE @Transport     UNIQUEIDENTIFIER = '4A6BE570-A055-4D3B-A89E-D25BBC0BF2E8';
DECLARE @Maskinservice UNIQUEIDENTIFIER = '01A93B46-E6ED-44FA-9ECF-FE07D3FD7212';
DECLARE @Markarbete    UNIQUEIDENTIFIER = '6AD5F8BA-902F-4C35-BFDD-EAD7931E48F3';
DECLARE @Arbetsledning UNIQUEIDENTIFIER = '8B510982-5DC4-4824-A4B7-24DA705B5D8C';
DECLARE @Snorojning    UNIQUEIDENTIFIER = 'FDBD90F9-6984-47A4-B7A8-1A44D4DC673B';

-- Bokningar
DECLARE @Bokning1  UNIQUEIDENTIFIER = '2735AC29-9C51-401D-A39B-47B196B846F8';
DECLARE @Bokning2  UNIQUEIDENTIFIER = 'B0B0799F-FD91-4FF9-81BC-897884B98B4C';
DECLARE @Bokning3  UNIQUEIDENTIFIER = 'D4D41171-CD12-4F40-8AA2-A632C45CA10D';
DECLARE @Bokning4  UNIQUEIDENTIFIER = 'FC6A7EE0-9A0C-4394-A7B4-EC54A675410A';
DECLARE @Bokning5  UNIQUEIDENTIFIER = '199EBD7E-B9A7-444E-9DD4-EFD7260D864F';
DECLARE @Bokning6  UNIQUEIDENTIFIER = '34FD42F2-C87B-44D1-9496-3E46F7B40164';
DECLARE @Bokning7  UNIQUEIDENTIFIER = '71836188-41C3-4039-86A7-63900786EEF8';
DECLARE @Bokning8  UNIQUEIDENTIFIER = '6FE7B57A-755E-43F8-BF30-AA3AD4FB2CA7';
DECLARE @Bokning9  UNIQUEIDENTIFIER = '05ACD4F0-9F21-429C-B290-A66D7E2C3E7A';
DECLARE @Bokning10 UNIQUEIDENTIFIER = 'B82EB557-FE76-4DB7-8331-E25FEBD2B9B2';
DECLARE @Bokning11 UNIQUEIDENTIFIER = '47E46FC9-BADC-4426-A35C-C4FCD89F86C1';
DECLARE @Bokning12 UNIQUEIDENTIFIER = '4D657255-832F-4951-8E58-22D9CB26BAD7';
DECLARE @Bokning13 UNIQUEIDENTIFIER = '9ED156C9-D0FD-4BB8-A4DE-03A30071E69D';
DECLARE @Bokning14 UNIQUEIDENTIFIER = '0B5D70EE-58B1-4948-8110-E6A8FCBB05AF';
DECLARE @Bokning15 UNIQUEIDENTIFIER = '7696118B-353B-43A5-A019-383DE42E356A';

BEGIN TRANSACTION;

-- ===== MASKINER =====
-- Dagspriserna är samma som på fakturaraderna i Invoices-seeden.

INSERT INTO Machines (Id, Name, Type, RegistrationNumber, PricePerDay, IsOutOfService)
VALUES
(@Gravmaskin,  N'Volvo EC220E',        N'Grävmaskin',  'GRV 220', 2500, 0),
(@Hjullastare, N'Volvo L60H',          N'Hjullastare', 'HJL 060', 1800, 0),
(@Minigravare, N'Kubota KX057-5',      N'Minigrävare', 'MIN 057', 1200, 0),
(@Mobilkran,   N'Liebherr LTM 1050',   N'Kran',        'KRN 105', 6500, 0),
(@Dumper,      N'Thwaites 9 ton',      N'Dumper',      'DMP 009', 900,  0),
-- Ur drift, så den går inte att välja i nya bokningar
(@Truck,       N'Toyota Traigo 48',    N'Gaffeltruck', 'TRK 048', 700,  1);

-- ===== TJÄNSTER =====
-- RequiredTitle är enum-namnet från JobTitle i Employees. NULL = alla får ta uppdraget.

INSERT INTO BusinessServices (Id, Name, Description, PricePerHour, IsActive, RequiredTitle)
VALUES
(@Rivning,       N'Rivning',       N'Rivning av byggnader och konstruktioner',  650, 1, 'MachineOperator'),
(@Gravning,      N'Grävning',      N'Schaktning och grävarbete',                 700, 1, 'ExcavatorOperator'),
(@Byggnation,    N'Byggnation',    N'Grund- och byggarbete',                     750, 1, 'Groundworker'),
(@Kranlyft,      N'Kranlyft',      N'Lyft med mobilkran',                        900, 1, 'CraneOperator'),
(@Transport,     N'Transport',     N'Transport av maskiner och material',        550, 1, 'Driver'),
(@Maskinservice, N'Maskinservice', N'Service och reparation av maskiner',        800, 1, 'Mechanic'),
(@Markarbete,    N'Markarbete',    N'Enklare markarbete, plantering och städning', 600, 1, NULL),
(@Arbetsledning, N'Arbetsledning', N'Arbetsledning på plats',                     850, 1, 'Supervisor'),
-- Inaktiv, så den går inte att välja i nya bokningar
(@Snorojning,    N'Snöröjning',    N'Snöröjning och sandning',                    500, 0, 'Driver');

-- ===== BOKNINGAR =====
-- Avslutade bokningar matchar fakturorna i Invoices-seeden (samma kund, tjänster och timmar).

INSERT INTO Bookings (Id, CreatedAt, StartsAt, EndsAt, Status, CustomerId, ProjectId, InvoiceId)
VALUES
-- Avslutade, med faktura
(@Bokning1,  '2026-09-01 10:00', '2026-09-07 07:00', '2026-09-07 16:00', 'Completed', @Kund2, NULL, @Faktura4),
(@Bokning2,  '2026-09-20 09:30', '2026-09-28 07:00', '2026-09-29 16:00', 'Completed', @Kund4, NULL, @Faktura6),
(@Bokning3,  '2026-10-02 14:00', '2026-10-12 07:00', '2026-10-16 16:00', 'Completed', @Kund2, NULL, @Faktura3),
(@Bokning4,  '2026-11-02 11:15', '2026-11-09 07:00', '2026-11-11 16:00', 'Completed', @Kund1, NULL, @Faktura2),
(@Bokning5,  '2026-11-10 08:45', '2026-11-16 07:00', '2026-11-16 16:00', 'Completed', @Kund3, NULL, @Faktura5),
(@Bokning6,  '2026-11-16 13:00', '2026-11-23 07:00', '2026-11-24 16:00', 'Completed', @Kund1, NULL, @Faktura1),
(@Bokning7,  '2026-11-24 10:30', '2026-11-30 07:00', '2026-11-30 12:00', 'Completed', @Kund3, NULL, @Faktura7),

-- Avbokad
(@Bokning8,  '2026-10-28 15:00', '2026-11-05 07:00', '2026-11-05 16:00', 'Cancelled', @Kund4, NULL, NULL),

-- Pågår just nu
(@Bokning9,  '2026-11-25 09:00', '2026-11-30 07:00', '2026-12-04 16:00', 'Booked',    @Kund1, NULL, NULL),

-- Kommande
(@Bokning10, '2026-11-27 10:00', '2026-12-03 07:00', '2026-12-03 16:00', 'Booked',    @Kund4, NULL, NULL),
(@Bokning11, '2026-11-26 14:30', '2026-12-07 07:00', '2026-12-11 16:00', 'Booked',    @Kund2, NULL, NULL),
(@Bokning12, '2026-11-30 08:00', '2026-12-08 08:00', '2026-12-08 15:00', 'Booked',    @Kund3, NULL, NULL),
(@Bokning13, '2026-12-01 11:00', '2026-12-14 07:00', '2026-12-16 16:00', 'Booked',    @Kund1, NULL, NULL),
(@Bokning14, '2026-12-01 16:00', '2027-01-11 07:00', '2027-01-15 16:00', 'Booked',    @Kund2, NULL, NULL),

-- Väntar på bekräftelse
(@Bokning15, '2026-12-02 09:00', '2026-12-21 08:00', '2026-12-21 12:00', 'Pending',   @Kund3, NULL, NULL);

-- ===== TJÄNSTER PÅ BOKNINGARNA =====
-- Namn och pris kopieras från tjänstelistan, precis som när en bokning skapas i appen.

INSERT INTO BookingServices (Id, BookingId, ServiceId, Name, EstimatedHours, PricePerHour, EmployeeId, FinishedAt)
SELECT NEWID(), v.BookingId, s.Id, s.Name, v.Hours, s.PricePerHour, NULL, NULL
FROM (VALUES
    (@Bokning1,  @Rivning,        8),
    (@Bokning2,  @Byggnation,    12),
    (@Bokning3,  @Byggnation,    40),
    (@Bokning4,  @Gravning,      24),
    (@Bokning5,  @Gravning,       6),
    (@Bokning6,  @Rivning,       16),
    (@Bokning7,  @Rivning,        4),
    (@Bokning8,  @Gravning,       8),
    (@Bokning9,  @Gravning,      24),
    (@Bokning9,  @Transport,      4),
    (@Bokning10, @Rivning,        5),
    (@Bokning11, @Gravning,      32),
    (@Bokning11, @Transport,      8),
    (@Bokning11, @Arbetsledning,  6),
    (@Bokning12, @Markarbete,     6),
    (@Bokning13, @Kranlyft,      12),
    (@Bokning13, @Byggnation,    20),
    (@Bokning14, @Byggnation,    40),
    (@Bokning14, @Maskinservice,  4),
    (@Bokning15, @Markarbete,     4)
) AS v (BookingId, ServiceId, Hours)
JOIN BusinessServices s ON s.Id = v.ServiceId;

-- ===== MASKINER PÅ BOKNINGARNA =====

INSERT INTO BookingMachines (Id, BookingId, MachineId, Name, PricePerDay)
SELECT NEWID(), v.BookingId, m.Id, m.Name, m.PricePerDay
FROM (VALUES
    (@Bokning2,  @Minigravare),
    (@Bokning3,  @Hjullastare),
    (@Bokning6,  @Gravmaskin),
    (@Bokning9,  @Gravmaskin),
    (@Bokning10, @Minigravare),
    (@Bokning11, @Gravmaskin),
    (@Bokning11, @Dumper),
    (@Bokning13, @Mobilkran),
    (@Bokning14, @Hjullastare)
) AS v (BookingId, MachineId)
JOIN Machines m ON m.Id = v.MachineId;

-- ===== ANSTÄLLDA =====
-- Id:n slumpas i Employees-seeden, så de hämtas via anställningsnummer och förnamn.

CREATE TABLE #Emp (Nr INT, Id UNIQUEIDENTIFIER);

IF OBJECT_ID('SoK_Employees.dbo.Employees') IS NOT NULL
    EXEC sp_executesql N'
        INSERT INTO #Emp (Nr, Id)
        SELECT e.EmployeeNumber, e.Id
        FROM SoK_Employees.dbo.Employees e
        JOIN (VALUES (1, N''Anders''), (2, N''Karin''), (3, N''Johan''), (5, N''Mikael''),
                     (13, N''Daniel''), (33, N''Gustav''), (35, N''Kristoffer''), (39, N''Erik''))
             AS s (Nr, FirstName) ON s.Nr = e.EmployeeNumber AND s.FirstName = e.FirstName';

-- Tagna tjänster. Avslutade bokningar är klarmarkerade.
UPDATE bs
SET EmployeeId = e.Id, FinishedAt = v.FinishedAt
FROM BookingServices bs
JOIN (VALUES
    (@Bokning1,  @Rivning,        1,  CAST('2026-09-07 16:00' AS DATETIME2)), -- Anders
    (@Bokning2,  @Byggnation,    13,  '2026-09-29 16:00'),                     -- Daniel
    (@Bokning3,  @Byggnation,    13,  '2026-10-16 16:00'),                     -- Daniel
    (@Bokning4,  @Gravning,       3,  '2026-11-11 16:00'),                     -- Johan
    (@Bokning5,  @Gravning,       3,  '2026-11-16 16:00'),                     -- Johan
    (@Bokning6,  @Rivning,        1,  '2026-11-24 16:00'),                     -- Anders
    (@Bokning7,  @Rivning,       39,  '2026-11-30 12:00'),                     -- Erik
    (@Bokning9,  @Gravning,       3,  NULL),                                   -- Johan, pågår
    (@Bokning9,  @Transport,      5,  NULL),                                   -- Mikael
    (@Bokning11, @Arbetsledning,  2,  NULL)                                    -- Karin
) AS v (BookingId, ServiceId, Nr, FinishedAt)
    ON v.BookingId = bs.BookingId AND v.ServiceId = bs.ServiceId
JOIN #Emp e ON e.Nr = v.Nr;

-- Rapporterad tid. Avslutade bokningar har samma timmar som fakturan.
INSERT INTO TimeEntries (Id, BookingServiceId, EmployeeId, WorkDate, Hours, Note, CreatedAt)
SELECT NEWID(), bs.Id, bs.EmployeeId, v.WorkDate, v.Hours, v.Note,
       DATEADD(HOUR, 17, CAST(v.WorkDate AS DATETIME2))
FROM (VALUES
    (@Bokning1, @Rivning,    CAST('2026-09-07' AS DATE), 8, N'Rivning av garage'),
    (@Bokning2, @Byggnation, '2026-09-28', 6, N'Formsättning'),
    (@Bokning2, @Byggnation, '2026-09-29', 6, N'Gjutning'),
    (@Bokning3, @Byggnation, '2026-10-12', 8, NULL),
    (@Bokning3, @Byggnation, '2026-10-13', 8, NULL),
    (@Bokning3, @Byggnation, '2026-10-14', 8, NULL),
    (@Bokning3, @Byggnation, '2026-10-15', 8, NULL),
    (@Bokning3, @Byggnation, '2026-10-16', 8, N'Klart, städat'),
    (@Bokning4, @Gravning,   '2026-11-09', 8, NULL),
    (@Bokning4, @Gravning,   '2026-11-10', 8, NULL),
    (@Bokning4, @Gravning,   '2026-11-11', 8, NULL),
    (@Bokning5, @Gravning,   '2026-11-16', 6, N'Dränering'),
    (@Bokning6, @Rivning,    '2026-11-23', 8, NULL),
    (@Bokning6, @Rivning,    '2026-11-24', 8, NULL),
    (@Bokning7, @Rivning,    '2026-11-30', 4, N'Rivning av altan'),
    (@Bokning9, @Gravning,   '2026-11-30', 8, N'Schakt för grund'),
    (@Bokning9, @Gravning,   '2026-12-01', 8, NULL)
) AS v (BookingId, ServiceId, WorkDate, Hours, Note)
JOIN BookingServices bs ON bs.BookingId = v.BookingId AND bs.ServiceId = v.ServiceId
WHERE bs.EmployeeId IS NOT NULL;

-- Anställda som admin har lagt till på bokningen
INSERT INTO BookingEmployees (Id, BookingId, EmployeeId)
SELECT NEWID(), v.BookingId, e.Id
FROM (VALUES
    (@Bokning13, 33), -- Gustav
    (@Bokning13, 35)  -- Kristoffer
) AS v (BookingId, Nr)
JOIN #Emp e ON e.Nr = v.Nr;

DROP TABLE #Emp;

COMMIT TRANSACTION;
