
CREATE TABLE Categoria (
    ID_CATEGORIA INT PRIMARY KEY IDENTITY(1,1),
    DESCRIPCION TEXT,
);


CREATE TABLE Pelicula (
    ID_PELICULA INT PRIMARY KEY IDENTITY(1,1),
    ID_CATEGORIA INT FOREIGN KEY REFERENCES Categoria(ID_CATEGORIA),
    TITULO TEXT,
    DESCRIPCION TEXT,
    ANIO_LANZAMIENTO INT,
    DURACION DECIMAL,
    CALIFICACION INT,
    FECHA_ALTA DATETIME
);


insert into Categoria(DESCRIPCION) values('Acción');

insert into Categoria(DESCRIPCION) values('Aventura');

insert into Categoria(DESCRIPCION) values('Terror');

insert into Categoria(DESCRIPCION) values('Drama');


select * from Categoria;

select * from Pelicula;