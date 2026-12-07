-- Er kørt på bbjdev_dk_db_ManagementBase. Skal kun køres én gang.

-- 1) Behandling: plads til lange navne (før kun 10 tegn)
ALTER TABLE Behandling ALTER COLUMN navn NVARCHAR(100) NOT NULL;
GO
UPDATE Behandling SET navn = RTRIM(navn);
GO

-- 2) Aabningstid: en række for hver ugedag (1 = mandag, 7 = søndag)
ALTER TABLE Aabningstid ADD
    Dag NVARCHAR(10) NOT NULL DEFAULT N'Mandag',
    ErLukket BIT NOT NULL DEFAULT 0;
GO
INSERT INTO Aabningstid (AabningstidId, Dag, Aabner, Lukker, ErLukket)
VALUES
(2, N'Tirsdag', '09:00', '19:00', 0),
(3, N'Onsdag', '09:00', '17:00', 0),
(4, N'Torsdag', '09:00', '19:00', 0),
(5, N'Fredag', '09:00', '15:00', 0),
(6, N'Lørdag', '09:00', '17:00', 1),
(7, N'Søndag', '09:00', '17:00', 1);
GO

-- 3) Salon: kun adresse og telefon. Den gamle tabel var tom
DROP TABLE Salon;
GO
CREATE TABLE Salon
(
    SalonId INT PRIMARY KEY,
    Adresse NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL
);
GO
INSERT INTO Salon (SalonId, Adresse, Telefon)
VALUES (1, N'Byvej 4, 3600 Frederikssund', N'60 60 84 63');
GO
