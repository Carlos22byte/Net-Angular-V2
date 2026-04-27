-- ussar la base de datos que se a creado
Use API_REST

--Creacion de las tabla de pelicula
CREATE TABLE Pelicula(
	IdPelicula INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(200),
	Duracion INT NOT NULL,
);

-- Creacion de la tabla de Sala Cine
CREATE TABLE SalaCine(
	IdSala INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(200),
	Estado INT NOT NULL DEFAULT 1
);


-- Las tabla de relacion
CREATE TABLE PeliculaSalaCine(
	IdPeliculaSala INT IDENTITY(1,1) PRIMARY KEY,
	IdSalaCine INT NOT NULL,
	FechaPublicacion DATETIME NOT NULL,
	FechaFin DATETIME NOT NULL,
	IdPelicula INT NOT NULL,


	CONSTRAINT FK_PeliculaSalaCine_Pelicula
		FOREIGN KEY (IdPelicula) REFERENCES Pelicula(IdPelicula),

	CONSTRAINT FK_PeliculaSalaCine_SalaCine
	FOREIGN KEY(IdSalaCine) REFERENCES SalaCine(IdSala)
)
