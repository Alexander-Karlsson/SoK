-- Seed-data för Employees: 40 anställda, lönevillkor och frånvaro.
-- Kör mot en TOM Employees-databas, efter Update-Database.
-- Konton skapas inte här, utan via knappen "Skapa saknade konton" i webben (lösenord !Förnamn123).

SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM Employees)
BEGIN
    PRINT N'Det finns redan anställda i databasen. Seed körs inte.';
    RETURN;
END

BEGIN TRANSACTION;

CREATE TABLE #E (
    Nr INT, FirstName NVARCHAR(50), LastName NVARCHAR(50), PersonalNumber NVARCHAR(20),
    Street NVARCHAR(50), Zip NVARCHAR(6), City NVARCHAR(50),
    EmName NVARCHAR(50), Relationship NVARCHAR(20),
    Title NVARCHAR(50), Department NVARCHAR(50), EmployeeType NVARCHAR(50),
    StartDate DATE, EndDate DATE NULL, Rate DECIMAL(18,2), IsActive BIT,
    Salary DECIMAL(18,2), TaxRate DECIMAL(5,2), Bank NVARCHAR(100),
    Id UNIQUEIDENTIFIER DEFAULT NEWID()
);

INSERT INTO #E (Nr, FirstName, LastName, PersonalNumber, Street, Zip, City, EmName, Relationship,
                Title, Department, EmployeeType, StartDate, EndDate, Rate, IsActive, Salary, TaxRate, Bank)
VALUES
(1,  N'Anders',     N'Lindqvist',  '19850312-1234', N'Storgatan 12',       '111 22', N'Stockholm',   N'Maria Lindqvist',   N'Partner', 'MachineOperator',      'Operations',      'Permanent', '2026-01-05', NULL,         100, 1, 34500, 30, N'Swedbank'),
(2,  N'Karin',      N'Holm',       '19900721-2345', N'Vasagatan 4',        '411 24', N'Göteborg',    N'Per Holm',          N'Make',    'Supervisor',           'Operations',      'Permanent', '2026-01-05', NULL,         100, 1, 42000, 32, N'Handelsbanken'),
(3,  N'Johan',      N'Ek',         '19780930-3456', N'Kungsgatan 8',       '211 49', N'Malmö',       N'Lena Ek',           N'Fru',     'ExcavatorOperator',    'Operations',      'Permanent', '2026-01-12', NULL,         100, 1, 36500, 30, N'Nordea'),
(4,  N'Sara',       N'Nyberg',     '19951104-4567', N'Drottninggatan 22',  '753 10', N'Uppsala',     N'Olof Nyberg',       N'Pappa',   'Developer',            'IT',              'Permanent', '2026-01-19', NULL,         100, 1, 45000, 32, N'SEB'),
(5,  N'Mikael',     N'Strand',     '19880215-5678', N'Hamngatan 3',        '602 22', N'Norrköping',  N'Anna Strand',       N'Partner', 'Driver',               'Logistics',       'Permanent', '2026-01-26', NULL,         100, 1, 31000, 30, N'Swedbank'),
(6,  N'Emma',       N'Berg',       '19970608-6789', N'Östra vägen 5',      '582 23', N'Linköping',   N'Karl Berg',         N'Bror',    'CustomerServiceAgent', 'CustomerService', 'Permanent', '2026-02-02', NULL,         100, 1, 29000, 29, N'ICA Banken'),
(7,  N'Peter',      N'Sandberg',   '19820419-7890', N'Skolgatan 14',       '702 11', N'Örebro',      N'Eva Sandberg',      N'Fru',     'CraneOperator',        'Operations',      'Permanent', '2026-02-02', '2026-09-30', 100, 0, 37000, 30, N'Nordea'),
(8,  N'Linda',      N'Åberg',      '19921227-8901', N'Parkvägen 9',        '722 15', N'Västerås',    N'Tomas Åberg',       N'Make',    'Accountant',           'Finance',         'Permanent', '2026-02-09', NULL,         100, 1, 41000, 31, N'Handelsbanken'),
(9,  N'Oskar',      N'Wallin',     '20010310-9012', N'Ringvägen 2',        '903 26', N'Umeå',        N'Petra Wallin',      N'Mamma',   'WarehouseWorker',      'Logistics',       'Hourly',    '2026-02-16', '2026-12-31', 50,  1, 15500, 29, N'Swedbank'),
(10, N'Jenny',      N'Forsberg',   '19870805-0123', N'Ågatan 7',           '553 18', N'Jönköping',   N'Mats Forsberg',     N'Make',    'SalesRepresentative',  'Sales',           'Permanent', '2026-02-23', NULL,         100, 1, 38000, 31, N'SEB'),
(11, N'Fredrik',    N'Lund',       '19750118-1357', N'Bergsgatan 11',      '252 25', N'Helsingborg', N'Helena Lund',       N'Fru',     'Mechanic',             'Operations',      'Permanent', '2026-03-02', NULL,         100, 1, 35500, 30, N'Nordea'),
(12, N'Hanna',      N'Sjöberg',    '19990923-2468', N'Strandvägen 16',     '352 30', N'Växjö',       N'Lars Sjöberg',      N'Pappa',   'MarketingSpecialist',  'Marketing',       'Temporary', '2026-03-02', '2026-08-31', 100, 0, 33000, 30, N'Swedbank'),
(13, N'Daniel',     N'Engström',   '19910402-3579', N'Torggatan 1',        '371 33', N'Karlskrona',  N'Sofia Engström',    N'Partner', 'Groundworker',         'Operations',      'Permanent', '2026-03-09', NULL,         100, 1, 32000, 30, N'Handelsbanken'),
(14, N'Malin',      N'Hedlund',    '19860711-4680', N'Järnvägsgatan 6',    '851 70', N'Sundsvall',   N'Jonas Hedlund',     N'Make',    'HrSpecialist',         'HumanResources',  'Permanent', '2026-03-16', NULL,         80,  1, 39000, 31, N'SEB'),
(15, N'Viktor',     N'Blom',       '20030129-5791', N'Lillgatan 3',        '651 84', N'Karlstad',    N'Carina Blom',       N'Mamma',   'WarehouseWorker',      'Logistics',       'Intern',    '2026-03-23', '2026-06-19', 100, 0, 12000, 28, N'ICA Banken'),
(16, N'Elin',       N'Dahl',       '19940614-6802', N'Nygatan 19',         '802 50', N'Gävle',       N'Robert Dahl',       N'Make',    'Developer',            'IT',              'Permanent', '2026-04-01', NULL,         100, 1, 47000, 32, N'Nordea'),
(17, N'Martin',     N'Holmgren',   '19800325-7913', N'Kyrkogatan 4',       '781 71', N'Borlänge',    N'Annika Holmgren',   N'Fru',     'TransportCoordinator', 'Logistics',       'Permanent', '2026-04-06', NULL,         100, 1, 40000, 31, N'Swedbank'),
(18, N'Ida',        N'Lindgren',   '19961030-8024', N'Smedjegatan 8',      '831 30', N'Östersund',   N'Erik Lindgren',     N'Bror',    'CustomerServiceAgent', 'CustomerService', 'Hourly',    '2026-04-13', NULL,         60,  1, 18000, 29, N'Handelsbanken'),
(19, N'Patrik',     N'Söderberg',  '19830507-9135', N'Fabriksgatan 10',    '941 32', N'Piteå',       N'Linnea Söderberg',  N'Fru',     'MachineOperator',      'Operations',      'Permanent', '2026-04-20', '2026-10-31', 100, 0, 34000, 30, N'SEB'),
(20, N'Sofia',      N'Axelsson',   '19980216-0246', N'Långgatan 21',       '432 41', N'Varberg',     N'Henrik Axelsson',   N'Pappa',   'SalesRepresentative',  'Sales',           'Permanent', '2026-05-04', NULL,         100, 1, 36000, 30, N'Nordea'),
(21, N'Henrik',     N'Wikström',   '19770822-1470', N'Södra vägen 13',     '503 38', N'Borås',       N'Camilla Wikström',  N'Fru',     'Supervisor',           'Operations',      'Permanent', '2026-05-04', NULL,         100, 1, 44000, 32, N'Swedbank'),
(22, N'Amanda',     N'Ekström',    '20000412-2581', N'Hantverkargatan 5',  '112 21', N'Stockholm',   N'Lisa Ekström',      N'Mamma',   'MarketingSpecialist',  'Marketing',       'Permanent', '2026-05-11', NULL,         100, 1, 35000, 30, N'SEB'),
(23, N'Robert',     N'Lundberg',   '19890117-3692', N'Göteborgsvägen 2',   '431 37', N'Mölndal',     N'Jessica Lundberg',  N'Partner', 'Driver',               'Logistics',       'Temporary', '2026-05-18', '2027-05-17', 100, 1, 30500, 30, N'Handelsbanken'),
(24, N'Matilda',    N'Falk',       '19931209-4703', N'Brogatan 17',        '302 42', N'Halmstad',    N'Niklas Falk',       N'Make',    'Accountant',           'Finance',         'Permanent', '2026-06-01', NULL,         100, 1, 40500, 31, N'Nordea'),
(25, N'Tove',       N'Hellström',  '19840628-5814', N'Industrivägen 4',    '721 34', N'Västerås',    N'Mattias Hellström', N'Make',    'ExcavatorOperator',    'Operations',      'Permanent', '2026-06-01', NULL,         100, 0, 36000, 30, N'Swedbank'),
(26, N'Julia',      N'Månsson',    '20020903-6925', N'Rosengatan 8',       '214 21', N'Malmö',       N'Stefan Månsson',    N'Pappa',   'CustomerServiceAgent', 'CustomerService', 'Intern',    '2026-06-08', '2026-08-14', 100, 0, 12000, 28, N'ICA Banken'),
(27, N'Andreas',    N'Björk',      '19790415-7036', N'Allégatan 12',       '503 32', N'Borås',       N'Therese Björk',     N'Fru',     'Mechanic',             'Operations',      'Permanent', '2026-06-15', NULL,         100, 1, 35000, 30, N'SEB'),
(28, N'Rebecka',    N'Lindström',  '19951122-8147', N'Kvarngatan 3',       '611 30', N'Nyköping',    N'Gustav Lindström',  N'Bror',    'Developer',            'IT',              'Temporary', '2026-07-01', '2026-12-31', 100, 1, 43000, 32, N'Handelsbanken'),
(29, N'Simon',      N'Nyström',    '19920306-9258', N'Tullgatan 9',        '262 32', N'Ängelholm',   N'Elsa Nyström',      N'Partner', 'Groundworker',         'Operations',      'Hourly',    '2026-07-06', NULL,         75,  1, 24000, 30, N'Swedbank'),
(30, N'Caroline',   N'Jakobsson',  '19880730-0369', N'Slottsgatan 15',     '641 30', N'Katrineholm', N'Magnus Jakobsson',  N'Make',    'HrSpecialist',         'HumanResources',  'Permanent', '2026-08-03', NULL,         100, 1, 38500, 31, N'Nordea'),
(31, N'Emil',       N'Sundqvist',  '19970114-1593', N'Stationsvägen 1',    '931 31', N'Skellefteå',  N'Karin Sundqvist',   N'Mamma',   'Driver',               'Logistics',       'Permanent', '2026-08-10', NULL,         100, 1, 31500, 30, N'SEB'),
(32, N'Josefin',    N'Holmberg',   '19900525-2604', N'Mästargatan 7',      '621 55', N'Visby',       N'Anton Holmberg',    N'Make',    'SalesRepresentative',  'Sales',           'Permanent', '2026-08-17', '2026-11-20', 100, 0, 37000, 31, N'Swedbank'),
(33, N'Gustav',     N'Edlund',     '19860919-3715', N'Lärkvägen 4',        '186 32', N'Vallentuna',  N'Moa Edlund',        N'Fru',     'CraneOperator',        'Operations',      'Permanent', '2026-09-01', NULL,         100, 1, 37500, 30, N'Handelsbanken'),
(34, N'Nora',       N'Wahlberg',   '20040217-4826', N'Björkvägen 2',       '177 30', N'Järfälla',    N'Lena Wahlberg',     N'Mamma',   'WarehouseWorker',      'Logistics',       'Intern',    '2026-09-07', '2026-12-18', 100, 1, 12000, 28, N'ICA Banken'),
(35, N'Kristoffer', N'Åström',     '19810603-5937', N'Mossvägen 6',        '136 46', N'Haninge',     N'Ulrika Åström',     N'Fru',     'Supervisor',           'Operations',      'Permanent', '2026-09-14', NULL,         100, 1, 43500, 32, N'Nordea'),
(36, N'Alva',       N'Grahn',      '19990811-6048', N'Hagagatan 10',       '113 47', N'Stockholm',   N'Filip Grahn',       N'Bror',    'MarketingSpecialist',  'Marketing',       'Hourly',    '2026-10-01', NULL,         50,  1, 17500, 29, N'Swedbank'),
(37, N'Lucas',      N'Berglund',   '19960304-7159', N'Ekvägen 3',          '175 44', N'Järfälla',    N'Ellen Berglund',    N'Partner', 'Developer',            'IT',              'Permanent', '2026-10-05', NULL,         100, 1, 46000, 32, N'SEB'),
(38, N'Maja',       N'Kvist',      '19931028-8260', N'Granvägen 8',        '187 32', N'Täby',        N'Olle Kvist',        N'Pappa',   'Accountant',           'Finance',         'Temporary', '2026-10-19', '2027-04-18', 100, 1, 39000, 31, N'Handelsbanken'),
(39, N'Erik',       N'Stenberg',   '19870722-9371', N'Tallvägen 11',       '196 31', N'Kungsängen',  N'Hanna Stenberg',    N'Fru',     'MachineOperator',      'Operations',      'Permanent', '2026-11-02', NULL,         100, 1, 34000, 30, N'Swedbank'),
(40, N'Felicia',    N'Lindahl',    '20010519-0482', N'Ängsvägen 5',        '183 30', N'Täby',        N'Mattias Lindahl',   N'Pappa',   'CustomerServiceAgent', 'CustomerService', 'Permanent', '2026-11-16', NULL,         100, 1, 28500, 29, N'Nordea');

-- Anställda (anställningsnummer = Nr, e-post utan åäö)
INSERT INTO Employees (Id, EmployeeNumber, FirstName, LastName, PersonalNumber, Email, PhoneNumber,
                       Address, Zipcode, City, EmergencyContactName, EmergencyContactNumber, Relationship,
                       Title, Department, EmployeeType, EmploymentDate, EmploymentEndDate,
                       EmployeeRate, VacationDaysPerYear, IsActive, UserId)
SELECT Id, Nr, FirstName, LastName, PersonalNumber,
       REPLACE(REPLACE(REPLACE(LOWER(FirstName + '.' + LastName), N'å', 'a'), N'ä', 'a'), N'ö', 'o') + '@sok.se',
       '070-' + RIGHT('0000000' + CAST(1234500 + Nr AS VARCHAR(7)), 7),
       Street, Zip, City, EmName,
       '073-' + RIGHT('0000000' + CAST(7654300 + Nr AS VARCHAR(7)), 7),
       Relationship, Title, Department, EmployeeType, StartDate, EndDate,
       Rate, 25, IsActive, NEWID()
FROM #E;

-- Sekvensen fortsätter efter de 40, så nästa anställd via webben får nr 41
ALTER SEQUENCE EmployeeNumber RESTART WITH 41;

-- Lönevillkor för alla
INSERT INTO EmployeePayrolls (Id, EmployeeId, Salary, TaxRate, BankName, BankAccount)
SELECT NEWID(), Id, Salary, TaxRate, Bank,
       '8327-9 ' + CAST(100000000 + Nr * 7919 AS VARCHAR(12))
FROM #E;

-- Frånvaro
CREATE TABLE #A (Nr INT, AbsenceType NVARCHAR(50), StartDate DATE, EndDate DATE, Reason NVARCHAR(500));

INSERT INTO #A VALUES
(1,  'Sick',        '2026-02-10', '2026-02-12', N'Influensa'),
(1,  'Vacation',    '2026-07-06', '2026-07-24', N'Sommarsemester'),
(1,  'Childcare',   '2026-10-14', '2026-10-14', N'Sjukt barn'),
(2,  'Vacation',    '2026-07-13', '2026-07-31', N'Sommarsemester'),
(2,  'Sick',        '2026-11-03', '2026-11-04', N'Förkylning'),
(3,  'Sick',        '2026-03-16', '2026-03-27', N'Ryggskada'),
(3,  'Vacation',    '2026-08-03', '2026-08-14', N'Sommarsemester'),
(4,  'Vacation',    '2026-06-22', '2026-07-10', N'Sommarsemester'),
(4,  'Other',       '2026-09-18', '2026-09-18', N'Flytt'),
(4,  'Sick',        '2026-11-23', '2026-11-25', N'Magsjuka'),
(5,  'Childcare',   '2026-04-07', '2026-04-08', N'VAB'),
(5,  'Vacation',    '2026-07-20', '2026-08-07', N'Sommarsemester'),
(6,  'Sick',        '2026-05-04', '2026-05-05', N'Migrän'),
(6,  'Vacation',    '2026-07-27', '2026-08-07', N'Sommarsemester'),
(7,  'Vacation',    '2026-07-06', '2026-07-17', N'Sommarsemester'),
(7,  'Sick',        '2026-09-01', '2026-09-03', N'Förkylning'),
(8,  'Childcare',   '2026-03-03', '2026-03-05', N'VAB'),
(8,  'Vacation',    '2026-07-06', '2026-07-31', N'Sommarsemester'),
(8,  'Sick',        '2026-10-26', '2026-10-28', N'Feber'),
(9,  'Sick',        '2026-04-20', '2026-04-21', N'Förkylning'),
(9,  'Vacation',    '2026-08-10', '2026-08-14', N'Semester'),
(10, 'Vacation',    '2026-06-29', '2026-07-17', N'Sommarsemester'),
(10, 'UnpaidLeave', '2026-10-05', '2026-10-09', N'Privata skäl'),
(11, 'Sick',        '2026-03-23', '2026-04-10', N'Knäoperation'),
(11, 'Vacation',    '2026-07-13', '2026-07-24', N'Sommarsemester'),
(12, 'Vacation',    '2026-07-06', '2026-07-10', N'Semester'),
(13, 'Childcare',   '2026-05-12', '2026-05-13', N'VAB'),
(13, 'Vacation',    '2026-07-27', '2026-08-14', N'Sommarsemester'),
(13, 'Sick',        '2026-11-17', '2026-11-18', N'Halsfluss'),
(14, 'Vacation',    '2026-07-06', '2026-07-24', N'Sommarsemester'),
(14, 'Other',       '2026-10-02', '2026-10-02', N'Läkarbesök'),
(15, 'Sick',        '2026-05-18', '2026-05-19', N'Förkylning'),
(16, 'Vacation',    '2026-07-13', '2026-08-07', N'Sommarsemester'),
(16, 'Sick',        '2026-10-12', '2026-10-14', N'Influensa'),
(17, 'Sick',        '2026-06-08', '2026-06-09', N'Magsjuka'),
(17, 'Vacation',    '2026-08-03', '2026-08-21', N'Sommarsemester'),
(17, 'Childcare',   '2026-11-10', '2026-11-11', N'VAB'),
(18, 'Vacation',    '2026-07-20', '2026-07-31', N'Sommarsemester'),
(19, 'Sick',        '2026-06-15', '2026-06-26', N'Ryggont'),
(19, 'Vacation',    '2026-08-03', '2026-08-07', N'Semester'),
(20, 'Vacation',    '2026-07-27', '2026-08-07', N'Sommarsemester'),
(20, 'Sick',        '2026-11-24', '2026-11-26', N'Förkylning'),
(21, 'Childcare',   '2026-06-02', '2026-06-03', N'VAB'),
(21, 'Vacation',    '2026-07-06', '2026-07-24', N'Sommarsemester'),
(22, 'Vacation',    '2026-07-13', '2026-07-24', N'Sommarsemester'),
(22, 'UnpaidLeave', '2026-09-21', '2026-09-25', N'Resa'),
(23, 'Sick',        '2026-08-24', '2026-08-26', N'Feber'),
(23, 'Vacation',    '2026-10-26', '2026-10-30', N'Höstlov'),
(24, 'Vacation',    '2026-07-20', '2026-07-31', N'Sommarsemester'),
(24, 'Childcare',   '2026-09-08', '2026-09-09', N'VAB'),
(25, 'Vacation',    '2026-07-06', '2026-07-10', N'Semester'),
(25, 'UnpaidLeave', '2026-11-02', '2027-02-26', N'Föräldraledighet'),
(26, 'Sick',        '2026-07-01', '2026-07-02', N'Förkylning'),
(27, 'Vacation',    '2026-07-27', '2026-08-07', N'Sommarsemester'),
(27, 'Sick',        '2026-10-19', '2026-10-30', N'Lunginflammation'),
(28, 'Vacation',    '2026-08-03', '2026-08-07', N'Semester'),
(28, 'Other',       '2026-11-13', '2026-11-13', N'Begravning'),
(29, 'Sick',        '2026-08-31', '2026-09-01', N'Migrän'),
(29, 'Vacation',    '2026-10-12', '2026-10-16', N'Semester'),
(30, 'Childcare',   '2026-09-15', '2026-09-16', N'VAB'),
(30, 'Vacation',    '2026-12-21', '2026-12-31', N'Julledighet'),
(31, 'Sick',        '2026-10-06', '2026-10-07', N'Förkylning'),
(32, 'Vacation',    '2026-09-28', '2026-10-02', N'Semester'),
(32, 'Sick',        '2026-11-09', '2026-11-10', N'Feber'),
(33, 'Sick',        '2026-10-20', '2026-10-22', N'Influensa'),
(33, 'Vacation',    '2026-12-28', '2027-01-08', N'Julledighet'),
(34, 'Other',       '2026-11-05', '2026-11-05', N'Tandläkarbesök'),
(35, 'Childcare',   '2026-10-27', '2026-10-28', N'VAB'),
(35, 'Vacation',    '2026-12-21', '2026-12-30', N'Julledighet'),
(36, 'Sick',        '2026-11-18', '2026-11-19', N'Förkylning'),
(37, 'Vacation',    '2026-11-02', '2026-11-06', N'Semester'),
(38, 'Sick',        '2026-11-11', '2026-11-13', N'Magsjuka'),
(39, 'Childcare',   '2026-11-24', '2026-11-24', N'VAB');

INSERT INTO Absences (Id, EmployeeId, AbsenceType, StartDate, EndDate, Reason)
SELECT NEWID(), e.Id, a.AbsenceType, a.StartDate, a.EndDate, a.Reason
FROM #A a
JOIN #E e ON e.Nr = a.Nr;

DROP TABLE #A;
DROP TABLE #E;

COMMIT;

PRINT N'Klart: 40 anställda, lönevillkor och frånvaro.';