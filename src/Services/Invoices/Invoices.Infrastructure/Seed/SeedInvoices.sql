-- Seed-data för Invoices: 3 extra mallar och 7 fakturor med rader.
-- Körs automatiskt när Invoices.Api startar, men bara om det inte finns några fakturor.

SET XACT_ABORT ON;

-- Finns det redan fakturor gör vi ingenting
IF EXISTS (SELECT 1 FROM Invoices)
BEGIN
    PRINT N'Det finns redan fakturor i databasen. Seed körs inte.';
    RETURN;
END

-- ===== FASTA ID:N =====
-- Samma id:n hos alla i gruppen, så att alla ser samma data.
-- Customers-seeden måste använda samma kund-id:n.

-- Kunder
DECLARE @Kund1 UNIQUEIDENTIFIER = 'F1AC15A9-34A4-4BF2-8A41-3633838A8D0F'; -- Bygg & Betong AB (företag)
DECLARE @Kund2 UNIQUEIDENTIFIER = 'CCDC75F4-BC2E-401A-9C0A-8FEBCE865CAA'; -- Grävtjänst Väst AB (företag)
DECLARE @Kund3 UNIQUEIDENTIFIER = '629B5CB1-C2A1-473F-AC27-3600BA4D09D7'; -- Anna Svensson (privatperson)
DECLARE @Kund4 UNIQUEIDENTIFIER = '57F8CDA3-0B56-4892-AC11-6A85AA763A24'; -- Erik Johansson (privatperson)

-- Mallar
DECLARE @StandardMall UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111'; -- finns redan via migrationen
DECLARE @JulMall      UNIQUEIDENTIFIER = '9DD1D59B-7108-4B10-A633-7476452FDDF7';
DECLARE @SommarMall   UNIQUEIDENTIFIER = '9FE3E854-39E3-49C6-91F8-D68BB1A24F5D';
DECLARE @NyarsMall    UNIQUEIDENTIFIER = 'A063DF66-38F1-46AA-B80F-CD1E78B70867'; -- NYTT

-- Fakturor
DECLARE @Faktura1 UNIQUEIDENTIFIER = '6085396A-05BA-4ED0-A6CF-016A1C0F0339';
DECLARE @Faktura2 UNIQUEIDENTIFIER = 'C12ECBA0-2B5D-4597-866B-F9B9EFE2E899';
DECLARE @Faktura3 UNIQUEIDENTIFIER = 'F85CBE55-BA98-418D-9CA4-4729E7E7A99C';
DECLARE @Faktura4 UNIQUEIDENTIFIER = '4501CAB1-29DC-4522-ACF6-120CB30D86E8';
DECLARE @Faktura5 UNIQUEIDENTIFIER = '74B0A028-18D8-4703-9699-06ADF01D045A';
DECLARE @Faktura6 UNIQUEIDENTIFIER = '24E636D9-700D-4152-9664-812FE4817D5C';
DECLARE @Faktura7 UNIQUEIDENTIFIER = '25EA97D4-9CE1-4586-AFB9-8D7BBD022CDB';

BEGIN TRANSACTION;

-- ===== MALLAR =====

INSERT INTO InvoicesTemplates
    (Id, CompanyName, CompanyNumber, VatNumber, CompanyAddress, CompanyPostalCode, CompanyCity,
     CompanyPhone, CompanyEmail, CompanyBankgiro, Logo, PrimaryColor, StandardText, OurReference,
     ActiveFrom, ActiveUntil)
VALUES
-- Julmall: aktiv i december
(@JulMall, N'Skrot & Korn AB', '112233-4455', 'SE112233445501',
 N'Storgatan 1', '111 22', N'Örebro', '070-123 12 33', 'faktura@sok.se', '123-4567',
 'images/logo.png', '#8b2e2e', N'God jul önskar Skrot & Korn!', N'Börje Gunnarsson',
 '2026-12-01', '2026-12-26'),

-- Sommarmall: har gått ut, så den hamnar under Arkiverade
(@SommarMall, N'Skrot & Korn AB', '112233-4455', 'SE112233445501',
 N'Storgatan 1', '111 22', N'Örebro', '070-123 12 33', 'faktura@sok.se', '123-4567',
 'images/logo.png', '#a7bcd0', N'Glad sommar önskar Skrot & Korn!', N'Börje Gunnarsson',
 '2026-06-01', '2026-08-31'),

-- NYTT: Nyårsmall: börjar dagen efter julmallen slutar, så den hamnar under Kommande
(@NyarsMall, N'Skrot & Korn AB', '112233-4455', 'SE112233445501',
 N'Storgatan 1', '111 22', N'Örebro', '070-123 12 33', 'faktura@sok.se', '123-4567',
 'images/logo.png', '#b8860b', N'Gott nytt år önskar Skrot & Korn!', N'Börje Gunnarsson',
 '2026-12-27', '2027-01-12');

-- ===== FAKTUROR =====
-- Belopp är uträknade i förväg: exkl. moms + moms = att betala.
-- Företag har 0 % moms, privatpersoner 25 %.

INSERT INTO Invoices
    (Id, CustomerId, TemplateId, InvoiceNumber, OcrReference, InvoiceDate, DueDate,
     AmountExclVat, VatAmount, TotalAmount, Status)
VALUES
-- 1. Företag, utkast
(@Faktura1, @Kund1, @StandardMall, '20261128090000', '20261128090000', '2026-11-28', '2026-12-28', 15400, 0, 15400, 'Draft'),

-- 2. Företag, skickad
(@Faktura2, @Kund1, @StandardMall, '20261115090000', '20261115090000', '2026-11-15', '2026-12-15', 16800, 0, 16800, 'Sent'),

-- 3. Företag, skickad men förfallodatum har passerat, så den visas som Förfallen
(@Faktura3, @Kund2, @StandardMall, '20261020090000', '20261020090000', '2026-10-20', '2026-11-19', 35400, 0, 35400, 'Sent'),

-- 4. Företag, betald
(@Faktura4, @Kund2, @StandardMall, '20260910090000', '20260910090000', '2026-09-10', '2026-10-10', 5200, 0, 5200, 'Paid'),

-- 5. Privatperson, skickad
(@Faktura5, @Kund3, @StandardMall, '20261120090000', '20261120090000', '2026-11-20', '2026-12-20', 4200, 1050, 5250, 'Sent'),

-- 6. Privatperson, betald
(@Faktura6, @Kund4, @StandardMall, '20261001090000', '20261001090000', '2026-10-01', '2026-10-31', 10200, 2550, 12750, 'Paid'),

-- 7. Privatperson, utkast med julmallen
(@Faktura7, @Kund3, @JulMall, '20261201090000', '20261201090000', '2026-12-01', '2026-12-31', 2600, 650, 3250, 'Draft');

-- ===== FAKTURARADER =====
-- Belopp = antal * pris. VatRate: 0 för företag, 0.25 för privatpersoner.

INSERT INTO InvoicesLines
    (Id, InvoiceId, LineNumber, Description, Quantity, Unit, UnitPrice, VatRate, Amount)
VALUES
-- Faktura 1
(NEWID(), @Faktura1, 1, N'Rivning',     16, 'Hours', 650,  0, 10400),
(NEWID(), @Faktura1, 2, N'Grävmaskin',   2, 'Days',  2500, 0, 5000),

-- Faktura 2
(NEWID(), @Faktura2, 1, N'Grävning',    24, 'Hours', 700,  0, 16800),

-- Faktura 3
(NEWID(), @Faktura3, 1, N'Byggnation',  40, 'Hours', 750,  0, 30000),
(NEWID(), @Faktura3, 2, N'Hjullastare',  3, 'Days',  1800, 0, 5400),

-- Faktura 4
(NEWID(), @Faktura4, 1, N'Rivning',      8, 'Hours', 650,  0, 5200),

-- Faktura 5
(NEWID(), @Faktura5, 1, N'Grävning',     6, 'Hours', 700,  0.25, 4200),

-- Faktura 6
(NEWID(), @Faktura6, 1, N'Byggnation',  12, 'Hours', 750,  0.25, 9000),
(NEWID(), @Faktura6, 2, N'Minigrävare',  1, 'Days',  1200, 0.25, 1200),

-- Faktura 7
(NEWID(), @Faktura7, 1, N'Rivning',      4, 'Hours', 650,  0.25, 2600);

COMMIT TRANSACTION;