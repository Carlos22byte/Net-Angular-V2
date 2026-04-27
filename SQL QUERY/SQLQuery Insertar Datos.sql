--CRUD PARA CONSULTA
--Consulta para crear

select * from SalaCine

--Insertar Datos
INSERT INTO Pelicula(Nombre, Duracion)
VALUES
('Los Avengadores', 100),
('Capitan America', 180),
('Resident Evil', 90),
('Power Rangers', 120)


-- Insertar Sala
INSERT INTO SalaCine(Nombre, Estado)
VALUES
('Sala Premium', 1), --1 Activo, 0 Inactivo
('Sala VIP',1),
('Sala 3D',0),
('Sala Normal',0)

--Insertar PeliculaSalaCine
INSERT INTO PeliculaSalaCine(IdSalaCine,IdPelicula, FechaPublicacion, FechaFin)
VALUES
(1, 1 , '2024-04-20 18:20:00', '2024-04-20 19:05:00'),
(2, 2 , '2024-04-20 18:20:00', '2024-04-20 19:05:00'),
(3, 2 , '2024-04-20 18:20:00', '2024-04-20 19:05:00'),
(3, 3 , '2024-04-20 18:20:00', '2024-04-20 19:05:00')
