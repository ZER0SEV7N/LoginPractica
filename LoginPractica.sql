-- Drop Database LoginPractica 
create database loginPractica 

use loginPractica
-- Tabla usuarios
create table usuarios (
	id int identity primary key,
	nombre char(50) not null,
	apellido char(50) not null,
	dni char(9) unique,
	email char(50) unique,
	pass char(64) not null,
	token char(10) null,
	expireToken datetime null
);
GO

-- Procedimiento para registrar
create procedure sp_registrar
	@nombre char(50),
	@apellido char(50),
	@dni char(9),
	@email char(50),
	@pass char(64)
	AS Begin
	DECLARE @hashedPass CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @pass),2);
	insert usuarios (nombre, apellido, dni, email, pass) values(@nombre, @apellido, @dni, @email, @hashedPass);
	END
Go

-- Procedimiento para loguearse
create procedure sp_login
	@email char(50),
	@pass char(64)
	AS begin
	DECLARE @hashedPass CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @pass),2);
	select * from usuarios where email = @email and pass = @hashedPass;
	end
Go

-- Procedimiento para guardarToken y expiracion
create procedure sp_guardarToken
	@email char(50),
	@token char(10),
	@expiracion datetime
AS Begin
	UPDATE usuarios SET token = @token, expireToken = @expiracion WHERE email = @email;
End
GO

-- Validar el link y cambiar contraseña
CREATE PROCEDURE sp_resetContrasena
	@token char(10),
	@newPass char(64)
AS BEGIN
	IF EXISTS (SELECT 1 FROM usuarios WHERE token = @token AND expiretoken > GETDATE())
	BEGIN
		DECLARE @hashedPass CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @newPass),2);
		UPDATE usuarios SET pass = @hashedPass, token = NULL, expireToken = NULL WHERE token = @token;
		SELECT CAST(1 AS BIT) AS Success
	END
	ELSE
	BEGIN
		SELECT CAST(0 AS BIT) AS Success;
	END
END
GO

-- Ejecutar procedimientos
EXEC sp_registrar
		@nombre = 'Daniel',
		@apellido = 'Singer',
		@dni = '123456798',
		@email = 'example@gmail.com',
		@pass = '123456';

EXEC sp_login 
	@email = 'example@gmail.com',
	@pass = '123456';


-- TRUNCATE TABLE usuarios;