-- ╔═══════════════════════════════════════════════════════════════╗
-- ║  Script SQL — Disciplina: Programação Comercial              ║
-- ║  Tópico: LINQ em C# + Entity Framework + MySQL               ║
-- ║  Execute este script no MySQL Workbench, phpMyAdmin ou CLI   ║
-- ╚═══════════════════════════════════════════════════════════════╝

-- 1) Criar o banco de dados
CREATE DATABASE IF NOT EXISTS Escola
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE Escola;

-- 2) Criar a tabela de alunos
CREATE TABLE IF NOT EXISTS alunos (
    id    INT          NOT NULL AUTO_INCREMENT,
    nome  VARCHAR(100) NOT NULL,
    idade INT          NOT NULL,
    nota  DOUBLE       NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 3) Inserir os dados do material da disciplina
INSERT INTO alunos (nome, idade, nota) VALUES
    ('João',  20, 8.0),
    ('Maria', 22, 9.5),
    ('Ana',   19, 7.0),
    ('Pedro', 23, 6.7);

-- ─────────────────────────────────────────────────────────────────
-- 4) Consultas equivalentes ao LINQ do material
-- ─────────────────────────────────────────────────────────────────

-- LINQ: where aluno.Nota > 7 orderby aluno.Nota descending
SELECT nome, idade, nota
FROM   alunos
WHERE  nota > 7
ORDER  BY nota DESC;

-- LINQ: Group By situação
SELECT
    CASE WHEN nota >= 7 THEN 'Aprovado' ELSE 'Reprovado' END AS situacao,
    COUNT(*) AS quantidade,
    AVG(nota) AS media_grupo
FROM alunos
GROUP BY situacao;

-- LINQ: Agregações (Count, Average, Max, Min)
SELECT
    COUNT(*)   AS total_alunos,
    AVG(nota)  AS media_turma,
    MAX(nota)  AS maior_nota,
    MIN(nota)  AS menor_nota,
    SUM(CASE WHEN nota > 7 THEN 1 ELSE 0 END) AS aprovados
FROM alunos;
