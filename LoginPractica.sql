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
	pass char(64) not null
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
	insert usuarios values(@nombre, @apellido, @dni, @email, @hashedPass);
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

-- Procedimiento para cambiarContraseña
create procedure sp_cambiarContrasena
	@email char(50),
	@pass char(64),
	@newPass char(64)
	AS Begin
	DECLARE @hashedOldPass CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @pass),2);
	DECLARE @hashedNewPass CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @newPass),2);
	UPDATE usuarios set pass = @hashedNewPass where email = @email and pass = @hashedOldPass;
	end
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

EXEC sp_cambiarContrasena
	@email = 'example@gmail.com',
	@pass = '123456',
	@newPass = '123456789';

-- TRUNCATE TABLE usuarios;