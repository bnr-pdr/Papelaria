-- =====================================================================
-- papelaria_db  |  02_seed_data.sql
-- Massa de teste para demonstração (especificação, seção 6)
-- Rodar DEPOIS de 01_create_schema.sql, com o banco recém-criado.
--
-- Todos os dados são fictícios. CPF/CNPJ têm dígito verificador válido
-- (para passar na validação do C#), mas não pertencem a ninguém.
-- =====================================================================

USE papelaria_db;

-- ---------------------------------------------------------------------
-- usuarios (senha padrão de todos: 123456, gravada como SHA-256 hex)
-- O C# deve gerar o hash da mesma forma: SHA-256 da senha em UTF-8,
-- convertido para hexadecimal com letras minúsculas.
-- ---------------------------------------------------------------------
INSERT INTO usuarios (id, nome, login, senha_hash, perfil) VALUES
    (1, 'Administrador do Sistema', 'admin',          SHA2('123456', 256), 'ADMIN'),
    (2, 'Mariana Alves',            'mariana.vendas', SHA2('123456', 256), 'VENDEDOR'),
    (3, 'Carlos Pereira',           'carlos.estoque', SHA2('123456', 256), 'ESTOQUISTA');

-- ---------------------------------------------------------------------
-- categorias
-- ---------------------------------------------------------------------
INSERT INTO categorias (id, nome, descricao) VALUES
    (1, 'Escolar',                   'Cadernos, mochilas, estojos e material escolar em geral'),
    (2, 'Escritório',                'Papel sulfite, grampeadores, pastas e organização'),
    (3, 'Informática & Suprimentos', 'Cartuchos, toners, pen drives e acessórios'),
    (4, 'Escrita & Desenho',         'Canetas, lápis, marcadores e material de arte'),
    (5, 'Livros & Papelaria Fina',   'Agendas, planners, cadernos especiais e presentes');

-- ---------------------------------------------------------------------
-- fornecedores (fictícios)
-- ---------------------------------------------------------------------
INSERT INTO fornecedores (id, razao_social, nome_fantasia, cnpj, telefone, email, contato_responsavel) VALUES
    (1, 'Distribuidora Folha Branca Ltda',          'Folha Branca', '11.222.333/0001-81', '(11) 3555-0101', 'vendas@folhabranca.example.com', 'Roberto Lima'),
    (2, 'Mega Escolar Atacadista Ltda',             'Mega Escolar', '44.555.666/0001-81', '(11) 3555-0202', 'pedidos@megaescolar.example.com', 'Fernanda Rocha'),
    (3, 'TintaCerta Suprimentos de Informática Ltda','TintaCerta',  '77.888.999/0001-81', '(11) 3555-0303', 'comercial@tintacerta.example.com', 'Paulo Nunes');

-- ---------------------------------------------------------------------
-- clientes: 1 pessoa física e 1 pessoa jurídica
-- ---------------------------------------------------------------------
INSERT INTO clientes (id, nome, cpf_cnpj, telefone, email, endereco) VALUES
    (1, 'Ana Beatriz Souza',        '123.456.789-09',     '(11) 95555-1234', 'ana.souza@example.com',
        'Rua das Flores, 120 - Centro, Osasco/SP'),
    (2, 'Contabilidade Exata Ltda', '12.131.415/0001-83', '(11) 3555-0404',  'contato@contabilexata.example.com',
        'Av. dos Autonomistas, 1500, sala 32 - Vila Yara, Osasco/SP');

-- ---------------------------------------------------------------------
-- produtos
-- ---------------------------------------------------------------------
INSERT INTO produtos (id, codigo_barras, nome, descricao, marca, preco_custo, preco_venda, categoria_id) VALUES
    (1, '2000000000011', 'Caderno 10 Matérias',            'Capa dura, 200 folhas, espiral',          'Tilibra', 18.50,  32.90, 1),
    (2, '2000000000028', 'Papel Sulfite A4 500 folhas',    'Gramatura 75 g/m², branco',               'Chamex',  19.90,  29.90, 2),
    (3, '2000000000035', 'Cartucho HP 664XL Preto',        'Alto rendimento, ~480 páginas',           'HP',      89.00, 139.90, 3),
    (4, '2000000000042', 'Caneta Esferográfica Azul',      'Ponta média 1.0 mm',                      'BIC',      0.90,   2.50, 4),
    (5, '2000000000059', 'Grampeador de Mesa 26/6',        'Capacidade de 25 folhas, metal',          'Jocar',   15.00,  27.90, 2),
    (6, '2000000000066', 'Planner 2027',                   'Semanal, capa dura, 176 páginas',         'Tilibra', 25.00,  49.90, 5);

-- ---------------------------------------------------------------------
-- estoque (1:1 com produtos)
-- Saldos ANTES da venda #1. Depois da venda ficam: caderno 40,
-- sulfite 60, caneta 200. Cartucho (3/5) e Planner (4/5) ficam
-- abaixo do mínimo de propósito, para o alerta de estoque baixo.
-- ---------------------------------------------------------------------
INSERT INTO estoque (produto_id, quantidade_atual, estoque_minimo, localizacao) VALUES
    (1,  42, 10, 'Corredor A - Prat. 1'),
    (2,  61, 15, 'Depósito - Palete 2'),
    (3,   3,  5, 'Balcão - Vitrine 1'),
    (4, 205, 50, 'Corredor B - Prat. 3'),
    (5,  15,  5, 'Corredor A - Prat. 4'),
    (6,   4,  5, 'Corredor C - Prat. 1');

-- Entrada inicial registrada na auditoria, para o histórico bater com o saldo
INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo_movimentacao, quantidade, motivo) VALUES
    (1, 3, 'ENTRADA',  42, 'Estoque inicial'),
    (2, 3, 'ENTRADA',  61, 'Estoque inicial'),
    (3, 3, 'ENTRADA',   3, 'Estoque inicial'),
    (4, 3, 'ENTRADA', 205, 'Estoque inicial'),
    (5, 3, 'ENTRADA',  15, 'Estoque inicial'),
    (6, 3, 'ENTRADA',   4, 'Estoque inicial');

-- ---------------------------------------------------------------------
-- fornecedor_produto (N:N) - Papel Sulfite com 2 fornecedores
-- ---------------------------------------------------------------------
INSERT INTO fornecedor_produto (fornecedor_id, produto_id, codigo_sku_fornecedor, preco_custo_fornecedor, prazo_entrega_dias) VALUES
    (1, 2, 'FB-SUL-A4-500', 19.90, 3),   -- Sulfite: Folha Branca, mais caro e mais rápido
    (2, 2, 'ME-A4-75G',     18.70, 7),   -- Sulfite: Mega Escolar, mais barato e mais lento
    (1, 1, 'FB-CAD-10M',    18.50, 3),
    (1, 6, 'FB-PLN-2027',   25.00, 5),
    (2, 4, 'ME-CAN-AZ-BIC',  0.90, 7),
    (2, 5, 'ME-GRA-266',    15.00, 7),
    (3, 3, 'TC-HP664XL-PT', 89.00, 4);

-- ---------------------------------------------------------------------
-- promocoes + promocao_produto (N:N)
-- Vigência relativa à data atual, para a campanha estar sempre ativa
-- no dia da apresentação (15 dias: hoje + 14).
-- ---------------------------------------------------------------------
INSERT INTO promocoes (id, nome, descricao, data_inicio, data_fim, ativa) VALUES
    (1, 'Semana do Escritório', 'Descontos em itens de escritório por 15 dias.',
        CURDATE(), DATE_ADD(CURDATE(), INTERVAL 14 DAY), 1);

INSERT INTO promocao_produto (promocao_id, produto_id, percentual_desconto, preco_promocional) VALUES
    (1, 2, 10.00, 26.91),   -- Sulfite:    29,90 - 10% = 26,91
    (1, 5, 15.00, 23.72);   -- Grampeador: 27,90 - 15% = 23,715 -> 23,72

-- ---------------------------------------------------------------------
-- pedidos_compra + itens_pedido_compra (N:N)
-- Pedido ABERTO de reposição do cartucho (estoque baixo). Fica aberto
-- para a demonstração do recebimento (que dá ENTRADA no estoque).
-- ---------------------------------------------------------------------
INSERT INTO pedidos_compra (id, fornecedor_id, usuario_id, data_previsao_entrega, valor_total, status) VALUES
    (1, 3, 3, DATE_ADD(CURDATE(), INTERVAL 4 DAY), 865.00, 'ABERTO');

INSERT INTO itens_pedido_compra (pedido_compra_id, produto_id, quantidade, custo_unitario, subtotal) VALUES
    (1, 3, 10, 86.50, 865.00);

-- ---------------------------------------------------------------------
-- Venda #1 - feita em transação, como o PDV fará:
-- cabeçalho -> itens -> baixa no estoque -> auditoria -> COMMIT
--
--   Caderno    2 x 32,90                    = 65,80
--   Sulfite    1 x 26,91 (preço promocional) = 26,91
--   Caneta     5 x  2,50 - 0,50 de desconto  = 12,00
--   valor_bruto 105,21 | desconto_total 0,50 | valor_total 104,71
-- ---------------------------------------------------------------------
START TRANSACTION;

INSERT INTO vendas (id, cliente_id, usuario_id, valor_bruto, desconto_total, valor_total, forma_pagamento, status) VALUES
    (1, 1, 2, 105.21, 0.50, 104.71, 'PIX', 'CONCLUIDA');

INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario, desconto_item, subtotal) VALUES
    (1, 1, 2, 32.90, 0.00, 65.80),
    (1, 2, 1, 26.91, 0.00, 26.91),
    (1, 4, 5,  2.50, 0.50, 12.00);

UPDATE estoque SET quantidade_atual = quantidade_atual - 2 WHERE produto_id = 1;
UPDATE estoque SET quantidade_atual = quantidade_atual - 1 WHERE produto_id = 2;
UPDATE estoque SET quantidade_atual = quantidade_atual - 5 WHERE produto_id = 4;

INSERT INTO movimentacoes_estoque (produto_id, usuario_id, tipo_movimentacao, quantidade, motivo) VALUES
    (1, 2, 'SAIDA', 2, 'Venda #1'),
    (2, 2, 'SAIDA', 1, 'Venda #1'),
    (4, 2, 'SAIDA', 5, 'Venda #1');

COMMIT;

-- =====================================================================
-- Conferência rápida (resultado esperado nos comentários)
-- =====================================================================

-- Quantidade de registros por tabela
SELECT 'usuarios' AS tabela, COUNT(*) AS registros FROM usuarios          -- 3
UNION ALL SELECT 'clientes',              COUNT(*) FROM clientes           -- 2
UNION ALL SELECT 'categorias',            COUNT(*) FROM categorias         -- 5
UNION ALL SELECT 'fornecedores',          COUNT(*) FROM fornecedores       -- 3
UNION ALL SELECT 'promocoes',             COUNT(*) FROM promocoes          -- 1
UNION ALL SELECT 'produtos',              COUNT(*) FROM produtos           -- 6
UNION ALL SELECT 'vendas',                COUNT(*) FROM vendas             -- 1
UNION ALL SELECT 'pedidos_compra',        COUNT(*) FROM pedidos_compra     -- 1
UNION ALL SELECT 'estoque',               COUNT(*) FROM estoque            -- 6
UNION ALL SELECT 'movimentacoes_estoque', COUNT(*) FROM movimentacoes_estoque -- 9
UNION ALL SELECT 'fornecedor_produto',    COUNT(*) FROM fornecedor_produto -- 7
UNION ALL SELECT 'promocao_produto',      COUNT(*) FROM promocao_produto   -- 2
UNION ALL SELECT 'itens_venda',           COUNT(*) FROM itens_venda        -- 3
UNION ALL SELECT 'itens_pedido_compra',   COUNT(*) FROM itens_pedido_compra; -- 1

-- Produtos com estoque baixo (esperado: Cartucho HP 3/5 e Planner 4/5)
SELECT p.nome, e.quantidade_atual, e.estoque_minimo
FROM produtos p
JOIN estoque e ON e.produto_id = p.id
WHERE e.quantidade_atual <= e.estoque_minimo;

-- Saldo do estoque x soma das movimentações (diferenca deve ser 0 em todas)
SELECT p.nome,
       e.quantidade_atual,
       SUM(CASE m.tipo_movimentacao WHEN 'ENTRADA' THEN m.quantidade
                                    WHEN 'SAIDA'   THEN -m.quantidade
                                    ELSE 0 END) AS saldo_movimentacoes,
       e.quantidade_atual - SUM(CASE m.tipo_movimentacao WHEN 'ENTRADA' THEN m.quantidade
                                                         WHEN 'SAIDA'   THEN -m.quantidade
                                                         ELSE 0 END) AS diferenca
FROM produtos p
JOIN estoque e ON e.produto_id = p.id
JOIN movimentacoes_estoque m ON m.produto_id = p.id
GROUP BY p.id, p.nome, e.quantidade_atual;
