create database loginPractica 

use loginPractica
create table usuarios (
	id int identity primary key,
	nombre char(50) not null,
	apellido char(50) not null,
	dni char(9) unique,
	email char(50) unique,
	pass char(50) not null
)

create procedure sp_registrar
	@nombre char(50),
	@apellido char(50),
	@dni char(9),
	@email char(50),
	@pass char(50)
	AS Begin
	insert usuarios values(@nombre, @apellido, @dni, @email, @pass);
	END
Go

create procedure sp_login
	@email char(50),
	@pass char(50)
	AS begin
	select * from usuarios where email = @email and pass = @pass;
	end
Go


sp_registrar
		@nombre = 'Daniel',
		@apellido = 'Singer',
		@dni = '123456798',
		@email = 'example@gmail.com',
		@pass = '123456'

sp_login 
	@email = 'example@gmail.com',
	@pass = '123456'

TRUNCATE TABLE usuarios;