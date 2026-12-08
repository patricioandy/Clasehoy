CREATE DATABASE Universidad;
GO
USE Universidad;
GO
CREATE TABLE Estudiante(
  Id INT PRIMARY KEY IDENTITY (1,1),
  Nombre VARCHAR (50) NOT NULL,
  Apellido VARCHAR (50) NOT NULL,
  Correo VARCHAR (100) NOT NULL
);
INSERT INTO Estudiante (Nombre, Apellido, Correo)
VALUES('Juan','Pérez','juanperez@gmail.com');
INSERT INTO Estudiante (Nombre, Apellido, Correo)
VALUES('Oscar','Sánchez','oscarsanchez@gmail.com');
INSERT INTO Estudiante (Nombre, Apellido, Correo)
VALUES('María','Paguay','mariapaguay@gmail.com')
SELECT * FROM Estudiante