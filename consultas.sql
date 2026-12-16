-- Equivalencia simplificada. Datos ficticios.
CREATE TABLE IF NOT EXISTS Paciente (
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 Nombre TEXT, Apellido TEXT, Cedula TEXT,
 FechaNacimiento BIGINT, Telefono TEXT, MedicoAsignado TEXT
);
CREATE UNIQUE INDEX IF NOT EXISTS Paciente_Cedula ON Paciente(Cedula);
INSERT INTO Paciente (Nombre, Apellido, Cedula, FechaNacimiento, Telefono, MedicoAsignado)
VALUES ('Ana', 'Torres', '0000000000', 630938592000000000, '', 'Dr. Juan Pérez - Cardiología');
SELECT * FROM Paciente;
SELECT COUNT(*) FROM Paciente WHERE Cedula = '0000000000';
-- DELETE FROM Paciente WHERE Id = ?;
