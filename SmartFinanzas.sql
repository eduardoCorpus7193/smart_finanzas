CREATE DATABASE SmartFinanzas;

USE SmartFinanzas;

CREATE TABLE catIngresos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CategoriaIngreso VARCHAR(120) NOT NULL,
);

CREATE TABLE catEgresos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CategoriaEgreso VARCHAR(120) NOT NULL,
);

SELECT * FROM Usuarios;
DROP TABLE Usuarios;

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Correo VARCHAR(120) NOT NULL UNIQUE,
    Contrasena VARCHAR (100) NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Saldo DECIMAL NOT NULL,
    SaldoAhorro DECIMAL NOT NULL,
    Edad INT NOT NULL,
    Administrador BIT NOT NULL,
);

CREATE TABLE PagosRecurrentes (
    Id INT PRIMARY KEY IDENTITY (1,1),
    Descripcion VARCHAR(150) NOT NULL,
    CantidadAPagar DECIMAL NOT NULL,
    Fecha DATETIME NOT NULL,
    IdUsuario INT NOT NULL,
    CONSTRAINT IdUsuarioPago
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (Id),
    SiguientePago DATETIME NOT NULL,
    MesPagado BIT,
);

CREATE TABLE Ingresos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CantidadIngreso DECIMAL NOT NULL,
    Fecha DATETIME NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT IdCategriaIngreso 
        FOREIGN KEY (IdCategoria)
        REFERENCES catIngresos (Id),
    IdUsuario INT NOT NULL,
    CONSTRAINT IdUsuarioIngreso
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (Id)
);

CREATE TABLE Egresos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CantidadEgreso DECIMAL NOT NULL,
    Fecha DATETIME NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT IdCategriaEgreso 
        FOREIGN KEY (IdCategoria)
        REFERENCES catEgresos (Id),
    IdUsuario INT NOT NULL,
    CONSTRAINT IdUsuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (Id)
);

CREATE TABLE MetasFinancieras (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Descripcion VARCHAR(120) NOT NULL,
    CantidadObjetivo DECIMAL(12, 2) NOT NULL,
    CantidadActual DECIMAL(12, 2) NOT NULL,
    FechaEstimada DATETIME NOT NULL,
    Porcentaje AS CantidadActual / CantidadObjetivo,
    IdUsuario INT NOT NULL,
    CONSTRAINT IdUsuarioMeta
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (ID)
);

insert into MetasFinancieras (Descripcion, CantidadObjetivo, CantidadActual, FechaEstimada, IdUsuario) 
values ('Ahorro', 8000, 2000, '2025-12-12', 5);

INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Comida');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Agua');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Luz');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Gas');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Internet');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Gasolina/transporte');
INSERT INTO catEgresos (CategoriaEgreso) VALUES ('Recreación');

INSERT INTO catIngresos (CategoriaIngreso) VALUES ('Nómina');
INSERT INTO catIngresos (CategoriaIngreso) VALUES ('Préstamo');
INSERT INTO catIngresos (CategoriaIngreso) VALUES ('Trabajo extra');
INSERT INTO catIngresos (CategoriaIngreso) VALUES ('Otros');

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('eduardo@gmail.com', 'password', 'Eduardo Corpus', 15001, 5001, 29, 1);

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('eduardouser@gmail.com', 'password', 'Eduardo User', 15001, 5001, 29, 0);

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('juan.perez@email.com', '1234', 'Juan Pérez', 2500.00, 500.00, 35, 1);

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('ana.vargas@email.com', '1234', 'Ana Gómez', 1500.50, 200.00, 28, 0);

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('juan@juan.com', '1234', 'Juan Pérez', 25000.00, 500.00, 35, 1);

INSERT INTO Usuarios (Correo, Contrasena, Nombre, Saldo, SaldoAhorro, Edad, Administrador) VALUES 
('ana@ana.com', '1234', 'Ana Gómez', 15000.50, 200.00, 28, 0);

INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) VALUES (15000.00, '2025-11-30', 1, 5);
INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) VALUES (2500.50, '2025-12-05', 3, 5);
INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) VALUES (120.75, '2025-12-08', 4, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (150.00, '2025-12-09', 2, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (780.00, '2025-12-10', 3, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (200.00, '2025-12-11', 4, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (650.00, '2025-12-12', 7, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (1300.00, '2025-12-13', 1, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (550.00, '2025-12-01', 5, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (1200.00, '2025-12-02', 1, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (350.50, '2025-12-03', 6, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (850.00, '2025-12-04', 7, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (450.00, '2025-12-06', 1, 5);
INSERT INTO Egresos (CantidadEgreso, Fecha, IdCategoria, IdUsuario) VALUES (220.00, '2025-12-07', 6, 5);
INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) VALUES (5000.00, '2025-12-15', 2, 5);
INSERT INTO Ingresos (CantidadIngreso, Fecha, IdCategoria, IdUsuario) VALUES (850.00, '2025-12-16', 3, 5); 
