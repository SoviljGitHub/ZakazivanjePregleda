-- =========================
-- PACIJENT
-- =========================
CREATE TABLE [dbo].[Pacijent](
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Ime] NVARCHAR(40) NOT NULL,
    [Prezime] NVARCHAR(40) NOT NULL,
    [DatumRodjenja] DATE NOT NULL,
    [Telefon] NVARCHAR(20) NOT NULL,
    [Email] NVARCHAR(50) NULL,
    [BrojKartice] NVARCHAR(20) NOT NULL,
    [Lozinka] NVARCHAR(100) NOT NULL
)
GO

ALTER TABLE [dbo].[Pacijent]
ADD CONSTRAINT PK_Pacijent PRIMARY KEY (ID)
GO

ALTER TABLE [dbo].[Pacijent]
ADD CONSTRAINT UQ_Pacijent_BrojKartice UNIQUE (BrojKartice)
GO

-- =========================
-- LEKAR
-- =========================
CREATE TABLE [dbo].[Lekar](
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Ime] NVARCHAR(40) NOT NULL,
    [Prezime] NVARCHAR(40) NOT NULL,
    [Specijalizacija] NVARCHAR(50) NOT NULL,
    [KorisnickoIme] NVARCHAR(50) NOT NULL,
    [Lozinka] NVARCHAR(100) NOT NULL,
    [BrojLicence] NVARCHAR(30)
)
GO

ALTER TABLE [dbo].[Lekar]
ADD CONSTRAINT PK_Lekar PRIMARY KEY (ID)
GO

ALTER TABLE Lekar
ADD CONSTRAINT UQ_Lekar_KorisnickoIme UNIQUE (KorisnickoIme)
GO

ALTER TABLE Lekar
DROP CONSTRAINT UQ_Lekar_KorisnickoIme

-- =========================
-- PREGLED
-- =========================
CREATE TABLE [dbo].[Pregled](
    [ID] INT IDENTITY(1,1) NOT NULL,
    [PacijentID] INT NOT NULL,
    [LekarID] INT NOT NULL,
    [DatumPregleda] DATE NOT NULL,
    [VremePregleda] TIME NOT NULL,
    [TipPregleda] NVARCHAR(50) NOT NULL,
    [Napomena] NVARCHAR(200) NULL
)
GO

ALTER TABLE [dbo].[Pregled]
ADD CONSTRAINT PK_Pregled PRIMARY KEY (ID)
GO

-- =========================
-- USLUGA
-- =========================
CREATE TABLE [dbo].[Usluga](
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Naziv] NVARCHAR(50) NOT NULL,
    [Trajanje] INT NOT NULL,
    [Cena] DECIMAL(10,2) NOT NULL
)
GO

ALTER TABLE [dbo].[Usluga]
ADD CONSTRAINT PK_Usluga PRIMARY KEY (ID)
GO

CREATE TABLE StavkaPregleda (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    PregledID INT NOT NULL,
    UslugaID INT NOT NULL,

    CONSTRAINT FK_Stavka_Pregled
        FOREIGN KEY (PregledID) REFERENCES Pregled(ID),

    CONSTRAINT FK_Stavka_Usluga
        FOREIGN KEY (UslugaID) REFERENCES Usluga(ID)
);

-- =========================
-- RELACIJE
-- =========================
ALTER TABLE [dbo].[Pregled]
ADD CONSTRAINT FK_Pregled_Pacijent
FOREIGN KEY (PacijentID) REFERENCES Pacijent(ID)
GO

ALTER TABLE [dbo].[Pregled]
ADD CONSTRAINT FK_Pregled_Lekar
FOREIGN KEY (LekarID) REFERENCES Lekar(ID)
GO


-- ==================================
-- PROVERA TERMINA (POSLOVNO PRAVILO)
-- ==================================
CREATE PROCEDURE ProveraTermina
(
    @LekarID INT,
    @Datum DATE,
    @Vreme TIME
)
AS
BEGIN
    SELECT COUNT(*) AS Ukupno
    FROM Pregled
    WHERE LekarID = @LekarID
    AND DatumPregleda = @Datum
    AND VremePregleda = @Vreme
END
GO

-- =====================
-- DODAVANJE PREGLEDA
-- =====================
CREATE PROCEDURE DodajPregled
(
    @PacijentID INT,
    @LekarID INT,
    @Datum DATE,
    @Vreme TIME,
    @Tip NVARCHAR(50),
    @Napomena NVARCHAR(200)
)
AS
BEGIN
    INSERT INTO Pregled
    (
        PacijentID, LekarID,
        DatumPregleda, VremePregleda,
        TipPregleda, Napomena
    )
    VALUES
    (
        @PacijentID, @LekarID,
        @Datum, @Vreme, @Tip, @Napomena
    );

    SELECT SCOPE_IDENTITY() AS ID;
END
GO

-- =====================
-- POVEZIVANJE PREGLEDA SA VISE USLUGA
-- =====================
CREATE PROCEDURE DodajStavkuPregleda
(
    @PregledID INT,
    @UslugaID INT
)
AS
BEGIN
    INSERT INTO StavkaPregleda (PregledID, UslugaID)
    VALUES (@PregledID, @UslugaID)
END
GO


-- ===================================
-- DAJ PREGLEDE ZA ULOGOVANOG PACIJENTA
-- ===================================
CREATE PROCEDURE DajPregledePacijenta
(
    @PacijentID INT
)
AS
BEGIN
    SELECT 
        p.ID,
        l.Ime + ' ' + l.Prezime AS Lekar,
        l.Specijalizacija,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena,

        STRING_AGG(u.Naziv, ', ') AS Usluga,
        SUM(u.Cena) AS Cena

    FROM Pregled p

    INNER JOIN Lekar l ON p.LekarID = l.ID
    INNER JOIN StavkaPregleda sp ON p.ID = sp.PregledID
    INNER JOIN Usluga u ON sp.UslugaID = u.ID

    WHERE p.PacijentID = @PacijentID

    GROUP BY 
        p.ID,
        l.Ime, l.Prezime,
        l.Specijalizacija,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena

    ORDER BY p.DatumPregleda DESC, p.VremePregleda DESC
END
GO

DROP PROCEDURE DajPregledePacijenta
GO

-- =====================
-- LEKAROVI PREGLEDI
-- =====================

CREATE PROCEDURE DajPregledePacijentaZaLekara
(
    @LekarID INT
)
AS
BEGIN
    SELECT 
        p.ID,
        pac.Ime + ' ' + pac.Prezime AS Pacijent,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena,

        STRING_AGG(u.Naziv, ', ') AS Usluga,
        SUM(u.Cena) AS Cena

    FROM Pregled p

    INNER JOIN Pacijent pac ON p.PacijentID = pac.ID
    INNER JOIN StavkaPregleda sp ON p.ID = sp.PregledID
    INNER JOIN Usluga u ON sp.UslugaID = u.ID

    WHERE p.LekarID = @LekarID

    GROUP BY 
        p.ID,
        pac.Ime, pac.Prezime,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena

    ORDER BY p.DatumPregleda, p.VremePregleda
END
GO

DROP PROCEDURE DajPregledePacijentaZaLekara
GO

-- ===============================
-- FILTER LEKARA ZA PREGLED (DATUM)
-- ===============================

CREATE PROCEDURE DajPregledeLekaraPoDatumu
(
    @LekarID INT,
    @Datum DATE
)
AS
BEGIN
    SELECT 
        p.ID,
        pac.Ime + ' ' + pac.Prezime AS Pacijent,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena,
        STRING_AGG(u.Naziv, ', ') AS Usluge,
        SUM(u.Cena) AS Cena
    FROM Pregled p
    INNER JOIN Pacijent pac ON p.PacijentID = pac.ID
    INNER JOIN StavkaPregleda sp ON p.ID = sp.PregledID
    INNER JOIN Usluga u ON sp.UslugaID = u.ID
    WHERE p.LekarID = @LekarID
      AND p.DatumPregleda = @Datum
    GROUP BY 
        p.ID,
        pac.Ime, pac.Prezime,
        p.DatumPregleda,
        p.VremePregleda,
        p.TipPregleda,
        p.Napomena
END
GO

-- =====================
-- ADMINOVI PREGLEDI
-- =====================
CREATE PROCEDURE DajPregledeZaAdmina
AS
BEGIN
    SELECT 
        pr.ID,
        pa.ID AS PacijentID,
        l.ID AS LekarID,

        pa.Ime + ' ' + pa.Prezime AS Pacijent,
        l.Ime + ' ' + l.Prezime AS Lekar,
        pr.DatumPregleda,
        pr.VremePregleda,
        STRING_AGG(u.Naziv, ', ') AS Usluge,
        pr.TipPregleda,
        SUM(u.Cena) AS Cena,
        pr.Napomena

    FROM Pregled pr
    INNER JOIN Pacijent pa ON pr.PacijentID = pa.ID
    INNER JOIN Lekar l ON pr.LekarID = l.ID
    INNER JOIN StavkaPregleda sp ON pr.ID = sp.PregledID
    INNER JOIN Usluga u ON sp.UslugaID = u.ID

    GROUP BY 
        pr.ID, pa.ID, l.ID,
        pa.Ime, pa.Prezime,
        l.Ime, l.Prezime,
        pr.DatumPregleda,
        pr.VremePregleda,
        pr.TipPregleda,
        pr.Napomena
END
GO

-- =====================
-- FILTER PO LEKARU ZA ADMINA
-- =====================
CREATE PROCEDURE DajPregledePoLekaru
(
    @LekarID INT
)
AS
BEGIN
    SELECT 
        pr.ID,
        pa.ID AS PacijentID,
        l.ID AS LekarID,
        pa.Ime + ' ' + pa.Prezime AS Pacijent,
        l.Ime + ' ' + l.Prezime AS Lekar,
        pr.DatumPregleda,
        pr.VremePregleda,
        STRING_AGG(u.Naziv, ', ') AS Usluge,
        pr.TipPregleda,
        SUM(u.Cena) AS Cena,
        pr.Napomena
    FROM Pregled pr
    INNER JOIN Pacijent pa ON pr.PacijentID = pa.ID
    INNER JOIN Lekar l ON pr.LekarID = l.ID
    INNER JOIN StavkaPregleda sp ON pr.ID = sp.PregledID
    INNER JOIN Usluga u ON sp.UslugaID = u.ID
    WHERE pr.LekarID = @LekarID
    GROUP BY 
        pr.ID, pa.ID, l.ID,
        pa.Ime, pa.Prezime,
        l.Ime, l.Prezime,
        pr.DatumPregleda,
        pr.VremePregleda,
        pr.TipPregleda,
        pr.Napomena
END
GO

-- =====================
-- FILTER PO PACIJENTU ZA ADMINA
-- =====================
CREATE PROCEDURE DajPregledePoPacijentu
(
    @PacijentID INT
)
AS
BEGIN
    SELECT 
        pr.ID,
        pa.ID AS PacijentID,
        l.ID AS LekarID,
        pa.Ime + ' ' + pa.Prezime AS Pacijent,
        l.Ime + ' ' + l.Prezime AS Lekar,
        pr.DatumPregleda,
        pr.VremePregleda,
        STRING_AGG(u.Naziv, ', ') AS Usluge,
        pr.TipPregleda,
        SUM(u.Cena) AS Cena,
        pr.Napomena
    FROM Pregled pr
    JOIN Pacijent pa ON pr.PacijentID = pa.ID
    JOIN Lekar l ON pr.LekarID = l.ID
    JOIN StavkaPregleda sp ON pr.ID = sp.PregledID
    JOIN Usluga u ON sp.UslugaID = u.ID
    WHERE pr.PacijentID = @PacijentID
    GROUP BY 
        pr.ID, pa.ID, l.ID,
        pa.Ime, pa.Prezime,
        l.Ime, l.Prezime,
        pr.DatumPregleda,
        pr.VremePregleda,
        pr.TipPregleda,
        pr.Napomena
END
GO

-- =========================
-- BRISANJE
-- =========================
CREATE PROCEDURE ObrisiPregled
(
    @ID INT
)
AS
BEGIN
    DELETE FROM StavkaPregleda
    WHERE PregledID = @ID

    DELETE FROM Pregled
    WHERE ID = @ID
END
GO

-- =========================
-- IZMENA
-- =========================
CREATE PROCEDURE IzmeniPregled
(
    @ID INT,
    @Datum DATE,
    @Vreme TIME,
    @Tip NVARCHAR(50),
    @Napomena NVARCHAR(200)
)
AS
BEGIN
    UPDATE Pregled
    SET 
        DatumPregleda = @Datum,
        VremePregleda = @Vreme,
        TipPregleda = @Tip,
        Napomena = @Napomena
    WHERE ID = @ID
END
GO

-- =========================
-- STAMPA PREGLEDA ZA PARAMETAR
-- =========================
CREATE PROCEDURE StampajPregledMaster
(
    @PregledID INT
)
AS
BEGIN
    SELECT 
        pr.ID,
        pa.Ime + ' ' + pa.Prezime AS Pacijent,
        l.Ime + ' ' + l.Prezime AS Lekar,
        pr.DatumPregleda,
        pr.VremePregleda,
        pr.TipPregleda,
        pr.Napomena
    FROM Pregled pr
    JOIN Pacijent pa ON pr.PacijentID = pa.ID
    JOIN Lekar l ON pr.LekarID = l.ID
    WHERE pr.ID = @PregledID
END
GO

-- =========================
-- STAMPA PREGLEDA ZA USLUGE
-- =========================
CREATE PROCEDURE StampajPregledUsluge
(
    @PregledID INT
)
AS
BEGIN
    SELECT 
        u.Naziv,
        u.Trajanje,
        u.Cena
    FROM StavkaPregleda sp
    JOIN Usluga u ON sp.UslugaID = u.ID
    WHERE sp.PregledID = @PregledID
END
GO

-- =========================
-- SVI LEKARI
-- =========================
CREATE PROCEDURE DajSveLekare
AS
BEGIN
    SELECT * FROM Lekar
END
GO

-- =========================
-- LEKARI ZA DROPDOWN
-- =========================
CREATE PROCEDURE DajLekareZaDDL
AS
BEGIN
    SELECT 
        ID,
        Ime + ' ' + Prezime + ' - ' + Specijalizacija AS ImePrezime
    FROM Lekar
END
GO

-- =========================
-- LOGIN LEKARA
-- =========================

CREATE PROCEDURE LoginLekar
(
    @KorisnickoIme NVARCHAR(50),
    @Lozinka NVARCHAR(100)
)
AS
BEGIN
    SELECT 
        ID,
        Ime,
        Prezime
    FROM Lekar
    WHERE KorisnickoIme=@KorisnickoIme
      AND Lozinka=@Lozinka
END
GO


-- =========================
-- DODAJ LEKARA
-- =========================
CREATE PROCEDURE DodajLekara
(
    @Ime NVARCHAR(40),
    @Prezime NVARCHAR(40),
    @Specijalizacija NVARCHAR(50),
    @BrojLicence NVARCHAR(30)
)
AS
BEGIN
    INSERT INTO Lekar
    (Ime, Prezime, Specijalizacija, BrojLicence)
    VALUES
    (@Ime, @Prezime, @Specijalizacija, @BrojLicence)
END
GO

-- =========================
-- REGISTRACIJA LEKARA
-- =========================

CREATE PROCEDURE RegistrujLekara
(
    @BrojLicence NVARCHAR(30),
    @KorisnickoIme NVARCHAR(50),
    @Lozinka NVARCHAR(100)
)
AS
BEGIN

    IF NOT EXISTS (SELECT 1 FROM Lekar WHERE BrojLicence = @BrojLicence)
    BEGIN
        RETURN
    END

    IF EXISTS (
        SELECT 1 FROM Lekar 
        WHERE BrojLicence = @BrojLicence 
        AND KorisnickoIme IS NOT NULL
    )
    BEGIN
        RETURN
    END

    UPDATE Lekar
    SET KorisnickoIme = @KorisnickoIme,
        Lozinka = @Lozinka
    WHERE BrojLicence = @BrojLicence

END
GO

-- =========================
-- OBRISI LEKARA
-- =========================
CREATE PROCEDURE ObrisiLekara
(
    @ID INT
)
AS
BEGIN
    DELETE FROM Lekar WHERE ID = @ID
END
GO

-- =========================
-- IZMENA LEKARA
-- =========================

CREATE PROCEDURE IzmeniLekara
(
    @ID INT,
    @Ime NVARCHAR(40),
    @Prezime NVARCHAR(40),
    @Specijalizacija NVARCHAR(50),
    @BrojLicence NVARCHAR(30)
)
AS
BEGIN

    UPDATE Lekar
    SET Ime = @Ime,
        Prezime = @Prezime,
        Specijalizacija = @Specijalizacija,
        BrojLicence = @BrojLicence
    WHERE ID = @ID

END
GO

-- =========================
-- SVI PACIJENTI
-- =========================
CREATE PROCEDURE DajSvePacijente
AS
BEGIN
    SELECT * FROM Pacijent
END
GO

-- =========================
-- DROPDOWN ZA PACIJENTA
-- =========================

CREATE PROCEDURE DajPacijenteZaDDL
AS
BEGIN
    SELECT 
        ID,
        Ime + ' ' + Prezime AS ImePrezime
    FROM Pacijent
END
GO

-- =========================
-- LOGIN PACIJENT
-- =========================

CREATE PROCEDURE LoginPacijent
(
    @BrojKartice NVARCHAR(20),
    @Lozinka NVARCHAR(100)
)
AS
BEGIN
    SELECT COUNT(*) AS Ukupno
    FROM Pacijent
    WHERE BrojKartice = @BrojKartice
      AND Lozinka = @Lozinka
END
GO

-- =========================
-- DODAJ PACIJENTA
-- =========================
CREATE PROCEDURE DodajPacijenta
(
    @BrojKartice NVARCHAR(20),
    @Ime NVARCHAR(40),
    @Prezime NVARCHAR(40),
    @DatumRodjenja DATE,
    @Telefon NVARCHAR(20),
    @Email NVARCHAR(50),
    @Lozinka NVARCHAR(100)
)
AS
BEGIN
    INSERT INTO Pacijent
    (BrojKartice, Ime, Prezime, DatumRodjenja, Telefon, Email, Lozinka)
    VALUES
    (@BrojKartice, @Ime, @Prezime, @DatumRodjenja, @Telefon, @Email, @Lozinka)
END
GO


-- =========================
-- SVE USLUGE
-- =========================
CREATE PROCEDURE DajSveUsluge
AS
BEGIN
    SELECT * FROM Usluga
END
GO

-- =========================
-- DODAJ USLUGU
-- =========================
CREATE PROCEDURE DodajUslugu
(
    @Naziv NVARCHAR(50),
    @Trajanje INT,
    @Cena DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO Usluga(Naziv, Trajanje, Cena)
    VALUES (@Naziv, @Trajanje, @Cena)
END
GO

-- =========================
-- OBRISI USLUGU
-- =========================
CREATE PROCEDURE ObrisiUslugu
(
    @ID INT
)
AS
BEGIN
    DELETE FROM StavkaPregleda WHERE UslugaID = @ID;
    DELETE FROM Usluga WHERE ID = @ID;
END
GO

-- =========================
-- IZMENA USLUGE
-- =========================
CREATE PROCEDURE IzmeniUslugu
(
    @ID INT,
    @Naziv NVARCHAR(50),
    @Trajanje INT,
    @Cena DECIMAL(10,2)
)
AS
BEGIN
    UPDATE Usluga
    SET Naziv = @Naziv,
        Trajanje = @Trajanje,
        Cena = @Cena
    WHERE ID = @ID
END
GO