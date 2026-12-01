CREATE DATABASE StockFlow;

USE StockFlow;

CREATE TABLE Categorias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL
);

CREATE TABLE Produtos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Preco DECIMAL(10,2) NOT NULL,
    Quantidade INT NOT NULL,
    IdCategoria INT NOT NULL,

    FOREIGN KEY (IdCategoria)
    REFERENCES Categorias(Id)
);

INSERT INTO Categorias (Nome) VALUES
('Informática'),
('Acessórios'),
('Periféricos'),
('Eletrônicos'),
('Outros');

USE StockFlow;

SELECT * FROM Categorias;
SELECT * FROM Produtos;