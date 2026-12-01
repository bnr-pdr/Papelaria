-- =====================================================================
-- papelaria_db  |  03_testes_restricoes.sql
-- Checklist item 04: prova que as restrições bloqueiam dados inválidos.
-- Rodar DEPOIS de 01_create_schema.sql e 02_seed_data.sql.
--
-- Cada teste tenta gravar algo proibido. Resultado esperado: "OK".
-- Tudo roda dentro de uma transação desfeita no final (ROLLBACK),
-- então os dados da massa de teste não são alterados.
-- =====================================================================

USE papelaria_db;

-- Tabela de resultados em MEMORY: não é desfeita pelo ROLLBACK
DROP TEMPORARY TABLE IF EXISTS resultados_teste;
CREATE TEMPORARY TABLE resultados_teste (
    n          INT AUTO_INCREMENT PRIMARY KEY,
    teste      VARCHAR(200),
    resultado  VARCHAR(10)
) ENGINE = MEMORY;

DROP PROCEDURE IF EXISTS sp_deve_falhar;

DELIMITER $$
-- Executa o comando e registra "OK" se o banco o bloqueou com erro
CREATE PROCEDURE sp_deve_falhar(IN p_teste VARCHAR(200), IN p_comando TEXT)
BEGIN
    DECLARE v_bloqueado INT DEFAULT 0;
    -- SQLWARNING também é necessário: no modo estrito, valor inválido em ENUM
    -- gera o erro 1265, que o MySQL classifica com SQLSTATE de aviso (01000)
    DECLARE CONTINUE HANDLER FOR SQLEXCEPTION, SQLWARNING SET v_bloqueado = 1;

    SET @cmd = p_comando;
    PREPARE stmt FROM @cmd;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;

    INSERT INTO resultados_teste (teste, resultado)
    VALUES (p_teste, IF(v_bloqueado = 1, 'OK', 'FALHOU'));
END$$
DELIMITER ;

START TRANSACTION;

-- CHECK
CALL sp_deve_falhar('CHECK: estoque negativo',
    'UPDATE estoque SET quantidade_atual = -1 WHERE produto_id = 3');
CALL sp_deve_falhar('CHECK: preço de venda negativo',
    'UPDATE produtos SET preco_venda = -10.00 WHERE id = 1');
CALL sp_deve_falhar('CHECK: preço de custo negativo',
    'UPDATE produtos SET preco_custo = -1.00 WHERE id = 1');
CALL sp_deve_falhar('CHECK: promoção com data_fim antes de data_inicio',
    'INSERT INTO promocoes (nome, data_inicio, data_fim) VALUES (''Teste'', ''2026-12-10'', ''2026-12-01'')');
CALL sp_deve_falhar('CHECK: desconto promocional acima de 100%',
    'UPDATE promocao_produto SET percentual_desconto = 150 WHERE promocao_id = 1 AND produto_id = 2');
CALL sp_deve_falhar('CHECK: desconto promocional igual a 0%',
    'UPDATE promocao_produto SET percentual_desconto = 0 WHERE promocao_id = 1 AND produto_id = 2');
CALL sp_deve_falhar('CHECK: item de venda com quantidade 0',
    'INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, subtotal) VALUES (1, 1, 0, 32.90, 0)');
CALL sp_deve_falhar('CHECK: movimentação sem motivo',
    'INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo_movimentacao, quantidade, motivo) VALUES (1, 3, ''AJUSTE'', 1, ''  '')');

-- UNIQUE
CALL sp_deve_falhar('UNIQUE: login repetido',
    'INSERT INTO usuarios (nome, login, senha_hash) VALUES (''Outro'', ''admin'', ''x'')');
CALL sp_deve_falhar('UNIQUE: CPF/CNPJ de cliente repetido',
    'INSERT INTO clientes (nome, cpf_cnpj) VALUES (''Outra'', ''123.456.789-09'')');
CALL sp_deve_falhar('UNIQUE: código de barras repetido',
    'INSERT INTO produtos (codigo_barras, nome, preco_custo, preco_venda, categoria_id) VALUES (''2000000000011'', ''X'', 1, 2, 1)');
CALL sp_deve_falhar('UNIQUE: segundo registro de estoque para o mesmo produto (1:1)',
    'INSERT INTO estoque (produto_id, quantidade_atual) VALUES (1, 10)');

-- FOREIGN KEY
CALL sp_deve_falhar('FK: produto com categoria inexistente',
    'INSERT INTO produtos (codigo_barras, nome, preco_custo, preco_venda, categoria_id) VALUES (''999'', ''X'', 1, 2, 999)');
CALL sp_deve_falhar('FK RESTRICT: excluir categoria que tem produtos',
    'DELETE FROM categorias WHERE id = 1');
CALL sp_deve_falhar('FK RESTRICT: excluir usuário que tem vendas',
    'DELETE FROM usuarios WHERE id = 2');
CALL sp_deve_falhar('FK RESTRICT: excluir produto que já foi vendido',
    'DELETE FROM produtos WHERE id = 1');

-- ENUM (modo estrito, padrão do MySQL 8)
CALL sp_deve_falhar('ENUM: forma de pagamento inválida',
    'INSERT INTO vendas (usuario_id, forma_pagamento) VALUES (2, ''BOLETO'')');

-- ON DELETE SET NULL: excluir o cliente mantém a venda, sem cliente
DELETE FROM clientes WHERE id = 1;
INSERT INTO resultados_teste (teste, resultado)
SELECT 'FK SET NULL: venda continua existindo após excluir o cliente',
       IF(cliente_id IS NULL, 'OK', 'FALHOU')
FROM vendas WHERE id = 1;

ROLLBACK;   -- desfaz qualquer alteração feita pelos testes

SELECT n, teste, resultado FROM resultados_teste ORDER BY n;

DROP PROCEDURE IF EXISTS sp_deve_falhar;
DROP TEMPORARY TABLE IF EXISTS resultados_teste;
