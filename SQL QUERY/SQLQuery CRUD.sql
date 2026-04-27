-- CREATE , READ, UPDATE, DELETE

-- READ
select * from Pelicula

--CREATE
INSERT INTO Pelicula(Nombre, Duracion)
VALUES
('Batman',120)

-- UPDATE
UPDATE Pelicula
SET Nombre = 'Los 4 Fantastico',
	Duracion = 130
WHERE IdPelicula = 5

