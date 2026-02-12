create database snookbar;
use snookbar;

-- drop database snookbar;

create table comandas(
	codigo int auto_increment primary key,
    cliente varchar (40) not null,
    criacao datetime not null

) auto_increment = 2000;

create table produtos(
	codigo int  auto_increment primary key,
    nome varchar(40) not null,
    valor decimal(10,2) not null

) auto_increment = 3000;

create table produtos_da_comanda(
	codigo int auto_increment primary key,
    codigo_comanda int not null,
    codigo_produto int not null,
    quantidade int not null,
    valor decimal(10,2) not null,
    foreign key (codigo_comanda) references comandas(codigo) on delete cascade,
	foreign key (codigo_produto) references produtos(codigo) on delete cascade 
) auto_increment = 4000;
