CREATE TABLE Aabningstid
(
    AabningstidId INT PRIMARY KEY,
    Aabner TIME NOT NULL,
    Lukker TIME NOT NULL,

    CONSTRAINT CK_Aabningstid_Tider
    CHECK (Lukker > Aabner)
);

INSERT INTO Aabningstid
(AabningstidId, Aabner, Lukker)
VALUES
(1, '09:00', '17:00');