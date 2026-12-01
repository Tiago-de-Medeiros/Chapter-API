CREATE DATABASE chapter;

USE Chapter;

CREATE TABLE Livros (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT,
    Disponivel BOOLEAN
);

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel) 
VALUES ('Titulo A', 120, 1);

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel) 
VALUES ('Titulo B', 220, 0);

-- UPDATE Livros SET Titulo = 'Titulo A1' Where Id = 1;

 -- DELETE FROM Livros WHERE Id = 1;

SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros;

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL
);

INSERT INTO Usuarios (Email, Senha) VALUES ('email@sp.br', '1234');

SELECT * FROM Usuarios WHERE email = 'email@sp.br' AND senha = '1234';