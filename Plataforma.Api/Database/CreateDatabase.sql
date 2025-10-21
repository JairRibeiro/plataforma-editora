-- =============================================
-- Script de Criação do Banco de Dados
-- Plataforma Editora
-- =============================================

USE master;
GO

-- Criar o banco de dados se não existir
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PlataformaEditoraDB')
BEGIN
    CREATE DATABASE PlataformaEditoraDB;
    PRINT 'Banco de dados PlataformaEditoraDB criado com sucesso.';
END
ELSE
BEGIN
    PRINT 'Banco de dados PlataformaEditoraDB já existe.';
END
GO

USE PlataformaEditoraDB;
GO

-- =============================================
-- Tabela: Escola
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Escola')
BEGIN
    CREATE TABLE Escola (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nome NVARCHAR(200) NOT NULL,
        CNPJ NVARCHAR(14) NOT NULL UNIQUE,
        Endereco NVARCHAR(500) NULL,
        Telefone NVARCHAR(20) NULL,
        DataCadastro DATETIME2 NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Tabela Escola criada com sucesso.';
END
GO

-- =============================================
-- Tabela: Aluno
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Aluno')
BEGIN
    CREATE TABLE Aluno (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nome NVARCHAR(200) NOT NULL,
        CPF NVARCHAR(11) NOT NULL UNIQUE,
        Email NVARCHAR(200) NOT NULL,
        Telefone NVARCHAR(20) NULL,
        DataNascimento DATETIME2 NOT NULL,
        DataMatricula DATETIME2 NOT NULL DEFAULT GETDATE(),
        EscolaId INT NOT NULL,
        CONSTRAINT FK_Aluno_Escola FOREIGN KEY (EscolaId) 
            REFERENCES Escola(Id)
    );
    PRINT 'Tabela Aluno criada com sucesso.';
END
GO

-- =============================================
-- Tabela: Parcela
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Parcela')
BEGIN
    CREATE TABLE Parcela (
        Id INT PRIMARY KEY IDENTITY(1,1),
        NumeroParcela INT NOT NULL,
        Valor DECIMAL(18,2) NOT NULL,
        DataVencimento DATETIME2 NOT NULL,
        DataPagamento DATETIME2 NULL,
        Status INT NOT NULL DEFAULT 0, -- 0: Pendente, 1: Paga, 2: Vencida
        Observacoes NVARCHAR(1000) NULL,
        AlunoId INT NOT NULL,
        CONSTRAINT FK_Parcela_Aluno FOREIGN KEY (AlunoId) 
            REFERENCES Aluno(Id) ON DELETE CASCADE
    );
    PRINT 'Tabela Parcela criada com sucesso.';
END
GO

-- =============================================
-- Índices para melhor performance
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Aluno_EscolaId')
BEGIN
    CREATE INDEX IX_Aluno_EscolaId ON Aluno(EscolaId);
    PRINT 'Índice IX_Aluno_EscolaId criado com sucesso.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Parcela_AlunoId')
BEGIN
    CREATE INDEX IX_Parcela_AlunoId ON Parcela(AlunoId);
    PRINT 'Índice IX_Parcela_AlunoId criado com sucesso.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Parcela_Status')
BEGIN
    CREATE INDEX IX_Parcela_Status ON Parcela(Status);
    PRINT 'Índice IX_Parcela_Status criado com sucesso.';
END
GO

-- =============================================
-- Dados de Exemplo (Seed Data)
-- =============================================

-- Inserir Escolas
IF NOT EXISTS (SELECT * FROM Escola WHERE CNPJ = '12345678000190')
BEGIN
    INSERT INTO Escola (Nome, CNPJ, Endereco, Telefone, DataCadastro)
    VALUES 
        ('Escola Estadual Dom Pedro II', '12345678000190', 'Rua das Flores, 123 - Centro', '1133334444', DATEADD(YEAR, -2, GETDATE())),
        ('Colégio Objetivo São Paulo', '98765432000145', 'Av. Paulista, 1500 - Bela Vista', '1144445555', DATEADD(YEAR, -3, GETDATE())),
        ('Instituto Educacional Aprender', '11223344000156', 'Rua Amazonas, 456 - Jardim América', '1155556666', DATEADD(MONTH, -18, GETDATE())),
        ('Centro de Ensino Excelência', '22334455000167', 'Av. Brasil, 789 - Vila Mariana', '1166667777', DATEADD(MONTH, -24, GETDATE())),
        ('Escola Técnica Futuro Brilhante', '33445566000178', 'Rua dos Pinheiros, 321 - Pinheiros', '1177778888', DATEADD(MONTH, -6, GETDATE()));
    PRINT 'Escolas inseridas com sucesso.';
END
GO

-- Inserir Alunos
IF NOT EXISTS (SELECT * FROM Aluno WHERE CPF = '12345678901')
BEGIN
    INSERT INTO Aluno (Nome, CPF, Email, Telefone, DataNascimento, DataMatricula, EscolaId)
    VALUES 
        -- Escola 1 (Dom Pedro II) - 3 alunos
        ('João Silva', '12345678901', 'joao@email.com', '11999998888', '2010-05-15', DATEADD(MONTH, -10, GETDATE()), 1),
        ('Maria Santos', '98765432109', 'maria@email.com', '11988887777', '2011-08-20', DATEADD(MONTH, -8, GETDATE()), 1),
        ('Pedro Oliveira', '45678912345', 'pedro@email.com', '11955554444', '2009-03-10', DATEADD(MONTH, -12, GETDATE()), 1),
        
        -- Escola 2 (Objetivo) - 3 alunos
        ('Ana Carolina Souza', '11122233344', 'ana.carolina@email.com', '11966667777', '2010-11-25', DATEADD(MONTH, -15, GETDATE()), 2),
        ('Carlos Eduardo Lima', '22233344455', 'carlos.edu@email.com', '11977778888', '2009-07-30', DATEADD(MONTH, -20, GETDATE()), 2),
        ('Beatriz Fernandes', '33344455566', 'beatriz.f@email.com', '11944443333', '2011-02-14', DATEADD(MONTH, -10, GETDATE()), 2),
        
        -- Escola 3 (Aprender) - 2 alunos
        ('Rafael Almeida', '44455566677', 'rafael.almeida@email.com', '11933332222', '2010-09-05', DATEADD(MONTH, -12, GETDATE()), 3),
        ('Juliana Costa', '55566677788', 'juliana.costa@email.com', '11922221111', '2012-01-18', DATEADD(MONTH, -8, GETDATE()), 3),
        
        -- Escola 4 (Excelência) - 2 alunos
        ('Lucas Martins', '66677788899', 'lucas.martins@email.com', '11911110000', '2009-12-22', DATEADD(MONTH, -18, GETDATE()), 4),
        ('Fernanda Ribeiro', '77788899900', 'fernanda.ribeiro@email.com', '11900009999', '2011-06-08', DATEADD(MONTH, -14, GETDATE()), 4),
        
        -- Escola 5 (Futuro Brilhante) - 2 alunos
        ('Gabriel Pereira', '88899900011', 'gabriel.pereira@email.com', '11999990000', '2010-04-17', DATEADD(MONTH, -6, GETDATE()), 5),
        ('Larissa Gomes', '99900011122', 'larissa.gomes@email.com', '11988880000', '2011-10-30', DATEADD(MONTH, -5, GETDATE()), 5);
    PRINT 'Alunos inseridos com sucesso.';
END
GO

-- Inserir Parcelas para João Silva (Aluno ID 1) - Escola 1
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 1)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -10, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 5 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 5 THEN DATEADD(DAY, -2, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 450.00, @DataVencimento, @DataPagamento, @Status, 1);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno João Silva inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Maria Santos (Aluno ID 2) - Escola 1
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 2)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -8, GETDATE());
    
    WHILE @i <= 10
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 7 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 7 THEN DATEADD(DAY, -1, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 480.00, @DataVencimento, @DataPagamento, @Status, 2);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Maria Santos inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Pedro Oliveira (Aluno ID 3) - Escola 1
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 3)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -12, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 3 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 3 THEN @DataVencimento
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 520.00, @DataVencimento, @DataPagamento, @Status, 3);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno Pedro Oliveira inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Ana Carolina Souza (Aluno ID 4) - Escola 2
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 4)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -15, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 10 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 10 THEN DATEADD(DAY, -3, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId)
        VALUES (@i, 680.00, @DataVencimento, @DataPagamento, @Status, 
                CASE WHEN @i = 1 THEN 'Desconto de matrícula antecipada' ELSE NULL END, 4);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Ana Carolina Souza inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Carlos Eduardo Lima (Aluno ID 5) - Escola 2
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 5)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -20, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 12 THEN 1
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 12 THEN DATEADD(DAY, -1, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 720.00, @DataVencimento, @DataPagamento, @Status, 5);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno Carlos Eduardo Lima inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Beatriz Fernandes (Aluno ID 6) - Escola 2
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 6)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -10, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 6 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 6 THEN @DataVencimento
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 650.00, @DataVencimento, @DataPagamento, @Status, 6);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Beatriz Fernandes inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Rafael Almeida (Aluno ID 7) - Escola 3
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 7)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -12, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 8 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 8 THEN DATEADD(DAY, -5, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId)
        VALUES (@i, 550.00, @DataVencimento, @DataPagamento, @Status,
                CASE WHEN @i = 3 THEN 'Pagamento via PIX' ELSE NULL END, 7);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno Rafael Almeida inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Juliana Costa (Aluno ID 8) - Escola 3
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 8)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -8, GETDATE());
    
    WHILE @i <= 10
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 4 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 4 THEN DATEADD(DAY, 2, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId)
        VALUES (@i, 530.00, @DataVencimento, @DataPagamento, @Status,
                CASE WHEN @i = 2 THEN 'Pagamento com atraso de 2 dias' ELSE NULL END, 8);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Juliana Costa inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Lucas Martins (Aluno ID 9) - Escola 4
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 9)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -18, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 11 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 11 THEN DATEADD(DAY, -4, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 780.00, @DataVencimento, @DataPagamento, @Status, 9);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno Lucas Martins inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Fernanda Ribeiro (Aluno ID 10) - Escola 4
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 10)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -14, GETDATE());
    
    WHILE @i <= 12
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 9 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 9 THEN @DataVencimento
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId)
        VALUES (@i, 750.00, @DataVencimento, @DataPagamento, @Status,
                CASE WHEN @i = 5 THEN 'Pagamento via boleto bancário' ELSE NULL END, 10);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Fernanda Ribeiro inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Gabriel Pereira (Aluno ID 11) - Escola 5
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 11)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -6, GETDATE());
    
    WHILE @i <= 6
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 3 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 3 THEN DATEADD(DAY, -2, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, AlunoId)
        VALUES (@i, 590.00, @DataVencimento, @DataPagamento, @Status, 11);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas do aluno Gabriel Pereira inseridas com sucesso.';
END
GO

-- Inserir Parcelas para Larissa Gomes (Aluno ID 12) - Escola 5
IF NOT EXISTS (SELECT * FROM Parcela WHERE AlunoId = 12)
BEGIN
    DECLARE @i INT = 1;
    DECLARE @DataBase DATETIME2 = DATEADD(MONTH, -5, GETDATE());
    
    WHILE @i <= 6
    BEGIN
        DECLARE @DataVencimento DATE = CAST(DATEADD(MONTH, @i, @DataBase) AS DATE);
        DECLARE @Status INT = CASE 
            WHEN @i <= 2 THEN 1
            WHEN @DataVencimento < CAST(GETDATE() AS DATE) THEN 2
            ELSE 0
        END;
        DECLARE @DataPagamento DATETIME2 = CASE 
            WHEN @i <= 2 THEN DATEADD(DAY, -1, @DataVencimento)
            ELSE NULL
        END;
        
        INSERT INTO Parcela (NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId)
        VALUES (@i, 610.00, @DataVencimento, @DataPagamento, @Status,
                CASE WHEN @i = 1 THEN 'Primeira mensalidade - desconto de boas-vindas' ELSE NULL END, 12);
        
        SET @i = @i + 1;
    END
    PRINT 'Parcelas da aluna Larissa Gomes inseridas com sucesso.';
END
GO


PRINT '==============================================';
PRINT 'Banco de dados configurado com sucesso!';
PRINT '==============================================';
PRINT 'Escolas cadastradas:';
SELECT Id, Nome, CNPJ FROM Escola;
PRINT '';
PRINT 'Alunos cadastrados:';
SELECT Id, Nome, CPF, Email FROM Aluno;
PRINT '';
GO
