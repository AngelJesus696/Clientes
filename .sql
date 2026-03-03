CREATE DATABASE Clientes

CREATE TABLE Cliente(
IdCliente int IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50) NOT NULL,
Telefono INT NOT NULL,
RFC VARCHAR(50) NOT NULL,
FechaRegistro DATE 
)

CREATE PROCEDURE ClienteGetAll
AS
BEGIN
	SELECT IdCliente, Nombre, Telefono, RFC, FechaRegistro FROM Cliente
END

CREATE PROCEDURE CLienteAdd
@Nombre VARCHAR(50),
@Telefono INT,
@RFC VARCHAR(50),
@FechaRegistro DATE
AS
BEGIN 
	INSERT INTO Cliente (Nombre, Telefono, RFC, FechaRegistro) VALUES (@Nombre, @Telefono, @RFC, @FechaRegistro)
END
	INSERT INTO Cliente (Nombre, Telefono, RFC, FechaRegistro) VALUES ('Angel', 5555, 'rega01', '2024-04-15')


CREATE PROCEDURE ClienteUpdate
@IdCliente INT,
@Nombre VARCHAR(50),
@Telefono INT,
@RFC VARCHAR(50),
@FechaRegistro DATE
AS
BEGIN 
	UPDATE Cliente
	SET Nombre = @Nombre,
		Telefono =  @Telefono,
		RFC = @RFC,
		FechaRegistro = @FechaRegistro
	WHERE IdCliente = @IdCliente

END

CREATE PROCEDURE ClienteGetById
@IdCliente INT
AS
BEGIN
	SELECT Nombre, Telefono, RFC, FechaRegistro FROM Cliente WHERE IdCliente = @IdCliente
END

CREATE PROCEDURE ClienteDelete
@IdCliente int
AS
BEGIN 
	DELETE FROM Cliente WHERE IdCliente = @IdCliente
END