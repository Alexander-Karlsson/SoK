-- Seed-data för Customers: 8 kunder, 4 företag och 4 privatpersoner.
-- Körs automatiskt när Customers.Api startar, men bara om det inte finns några kunder.
-- De fyra första har samma id:n som i Invoices- och Bookings-seeden.
-- Inloggningskonton skapas inte här. Kunderna kan inte logga in förrän ett konto kopplas till dem.

SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM Customers)
BEGIN
    PRINT N'Det finns redan kunder i databasen. Seed körs inte.';
    RETURN;
END

-- ===== FASTA ID:N =====
-- Samma id:n hos alla i gruppen, så att alla ser samma data.

DECLARE @Kund1 UNIQUEIDENTIFIER = 'F1AC15A9-34A4-4BF2-8A41-3633838A8D0F'; -- Bygg & Betong AB
DECLARE @Kund2 UNIQUEIDENTIFIER = 'CCDC75F4-BC2E-401A-9C0A-8FEBCE865CAA'; -- Grävtjänst Väst AB
DECLARE @Kund3 UNIQUEIDENTIFIER = '629B5CB1-C2A1-473F-AC27-3600BA4D09D7'; -- Anna Svensson
DECLARE @Kund4 UNIQUEIDENTIFIER = '57F8CDA3-0B56-4892-AC11-6A85AA763A24'; -- Erik Johansson
DECLARE @Kund5 UNIQUEIDENTIFIER = '222B6EBB-C699-4AAA-A13E-AB54A47E86AF'; -- Norrlands Mark & Anläggning AB
DECLARE @Kund6 UNIQUEIDENTIFIER = '80982BE1-9D5F-41C8-8A79-5B2DA4354F77'; -- Fastighets AB Kvarnen
DECLARE @Kund7 UNIQUEIDENTIFIER = '1E6A7415-EDAC-4F89-95AE-982470881949'; -- Lisa Karlsson
DECLARE @Kund8 UNIQUEIDENTIFIER = 'A081DF00-B0E6-44C2-B2E1-650883EDFEA5'; -- Mats Olofsson (inaktiv)

BEGIN TRANSACTION;

-- ===== FÖRETAG =====

INSERT INTO Customers
    (Id, CustomerNumber, CustomerType, FirstName, LastName, CompanyName, OrganisationNumber, ContactPerson,
     Address, PostalCode, City, Phone, Email, Preferences, IsActive)
VALUES
(@Kund1, 'CUST-10001', 'Company', NULL, NULL, N'Bygg & Betong AB', '556123-4567', N'Lars Berg',
 N'Industrigatan 14', '702 27', N'Örebro', '019-12 34 50', 'info@byggbetong.se',
 N'Vill ha fakturan via e-post. Arbetar helst vardagar 07–16.', 1),

(@Kund2, 'CUST-10002', 'Company', NULL, NULL, N'Grävtjänst Väst AB', '556987-6543', N'Sanna Ek',
 N'Hamnvägen 3', '417 64', N'Göteborg', '031-98 76 50', 'kontakt@gravtjanstvast.se',
 N'Behöver alltid grävmaskinist med egen maskin.', 1),

(@Kund5, 'CUST-10005', 'Company', NULL, NULL, N'Norrlands Mark & Anläggning AB', '556444-1122', N'Jonas Holm',
 N'Skogsvägen 21', '903 47', N'Umeå', '090-14 22 10', 'order@norrlandsmark.se',
 NULL, 1),

(@Kund6, 'CUST-10006', 'Company', NULL, NULL, N'Fastighets AB Kvarnen', '556777-8899', N'Petra Lund',
 N'Kvarngatan 8', '753 20', N'Uppsala', '018-55 66 70', 'forvaltning@kvarnen.se',
 N'Kontakta fastighetsskötaren innan arbete påbörjas.', 1);

-- ===== PRIVATPERSONER =====

INSERT INTO Customers
    (Id, CustomerNumber, CustomerType, FirstName, LastName, CompanyName, OrganisationNumber, ContactPerson,
     Address, PostalCode, City, Phone, Email, Preferences, IsActive)
VALUES
(@Kund3, 'CUST-10003', 'PrivatePerson', N'Anna', N'Svensson', NULL, NULL, NULL,
 N'Björkvägen 5', '703 62', N'Örebro', '070-111 22 33', 'anna.svensson@example.com',
 N'Hund på tomten, ring innan ni kommer.', 1),

(@Kund4, 'CUST-10004', 'PrivatePerson', N'Erik', N'Johansson', NULL, NULL, NULL,
 N'Ängsgatan 12', '582 22', N'Linköping', '070-444 55 66', 'erik.johansson@example.com',
 NULL, 1),

(@Kund7, 'CUST-10007', 'PrivatePerson', N'Lisa', N'Karlsson', NULL, NULL, NULL,
 N'Sjövägen 2', '722 14', N'Västerås', '073-777 88 99', 'lisa.karlsson@example.com',
 NULL, 1),

-- Inaktiv kund
(@Kund8, 'CUST-10008', 'PrivatePerson', N'Mats', N'Olofsson', NULL, NULL, NULL,
 N'Gamla vägen 7', '691 31', N'Karlskoga', '076-123 45 67', 'mats.olofsson@example.com',
 NULL, 0);

-- Sekvensen fortsätter efter de 8, så nästa kund via webben får CUST-10009
ALTER SEQUENCE CustomerNumberSequence RESTART WITH 10009;

COMMIT TRANSACTION;
