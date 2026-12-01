-- =====================================================================
-- papelaria_db  |  01_create_schema.sql
-- Sistema de Gerenciamento de Papelaria - estrutura do banco
-- MySQL 8.0.16+ (CHECK só é aplicado a partir da 8.0.16) / InnoDB / utf8mb4
--
-- Ordem de criação segue a especificação (seção 3):
--   Etapa 1: tabelas independentes
--   Etapa 2: produtos, vendas, pedidos_compra
--   Etapa 3: estoque, movimentações e as 4 tabelas N:N
--   Etapa 4: índices de pesquisa (a massa de teste fica em 02_seed_data.sql)
--
-- ATENÇÃO: este script APAGA e recria o schema papelaria_db.
-- =====================================================================

DROP DATABASE IF EXISTS papelaria_db;

CREATE DATABASE papelaria_db
    DEFAULT CHARACTER SET utf8mb4
    DEFAULT COLLATE utf8mb4_unicode_ci;

USE papelaria_db;

SET default_storage_engine = InnoDB;

-- =====================================================================
-- ETAPA 1 - Tabelas base (sem chaves estrangeiras)
-- =====================================================================

-- 1. usuarios: operadores do sistema e perfil de acesso
CREATE TABLE usuarios (
    id          INT           NOT NULL AUTO_INCREMENT,
    nome        VARCHAR(100)  NOT NULL,
    login       VARCHAR(50)   NOT NULL,
    senha_hash  VARCHAR(255)  NOT NULL,             -- SHA-256 em hexadecimal minúsculo (64 caracteres)
    perfil      ENUM('ADMIN','VENDEDOR','ESTOQUISTA') NOT NULL DEFAULT 'VENDEDOR',
    ativo       TINYINT(1)    NOT NULL DEFAULT 1,
    criado_em   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_usuarios PRIMARY KEY (id),
    CONSTRAINT uk_usuarios_login UNIQUE (login),
    CONSTRAINT chk_usuarios_ativo CHECK (ativo IN (0,1))
) ENGINE = InnoDB;

-- 2. clientes: pessoas físicas e jurídicas
CREATE TABLE clientes (
    id          INT           NOT NULL AUTO_INCREMENT,
    nome        VARCHAR(120)  NOT NULL,
    cpf_cnpj    VARCHAR(18)   NOT NULL,             -- formatado: 000.000.000-00 ou 00.000.000/0000-00
    telefone    VARCHAR(20)   NULL,
    email       VARCHAR(120)  NULL,
    endereco    VARCHAR(255)  NULL,
    criado_em   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_clientes PRIMARY KEY (id),
    CONSTRAINT uk_clientes_cpf_cnpj UNIQUE (cpf_cnpj)
) ENGINE = InnoDB;

-- 3. categorias: classificação dos produtos
CREATE TABLE categorias (
    id          INT           NOT NULL AUTO_INCREMENT,
    nome        VARCHAR(80)   NOT NULL,
    descricao   VARCHAR(255)  NULL,
    CONSTRAINT pk_categorias PRIMARY KEY (id),
    CONSTRAINT uk_categorias_nome UNIQUE (nome)
) ENGINE = InnoDB;

-- 4. fornecedores: distribuidoras e fabricantes
CREATE TABLE fornecedores (
    id                   INT           NOT NULL AUTO_INCREMENT,
    razao_social         VARCHAR(150)  NOT NULL,
    nome_fantasia        VARCHAR(120)  NULL,
    cnpj                 VARCHAR(18)   NOT NULL,
    telefone             VARCHAR(20)   NOT NULL,
    email                VARCHAR(120)  NULL,
    contato_responsavel  VARCHAR(100)  NULL,
    CONSTRAINT pk_fornecedores PRIMARY KEY (id),
    CONSTRAINT uk_fornecedores_cnpj UNIQUE (cnpj)
) ENGINE = InnoDB;

-- 5. promocoes: campanhas promocionais
CREATE TABLE promocoes (
    id           INT           NOT NULL AUTO_INCREMENT,
    nome         VARCHAR(100)  NOT NULL,
    descricao    TEXT          NULL,
    data_inicio  DATE          NOT NULL,
    data_fim     DATE          NOT NULL,
    ativa        TINYINT(1)    NOT NULL DEFAULT 1,
    CONSTRAINT pk_promocoes PRIMARY KEY (id),
    CONSTRAINT chk_promocoes_periodo CHECK (data_fim >= data_inicio),
    CONSTRAINT chk_promocoes_ativa   CHECK (ativa IN (0,1))
) ENGINE = InnoDB;

-- =====================================================================
-- ETAPA 2 - Núcleo: catálogo e cabeçalhos de venda/compra
-- =====================================================================

-- 6. produtos: catálogo de mercadorias
CREATE TABLE produtos (
    id             INT            NOT NULL AUTO_INCREMENT,
    codigo_barras  VARCHAR(50)    NOT NULL,
    nome           VARCHAR(120)   NOT NULL,
    descricao      TEXT           NULL,
    marca          VARCHAR(80)    NULL,
    preco_custo    DECIMAL(10,2)  NOT NULL,
    preco_venda    DECIMAL(10,2)  NOT NULL,
    categoria_id   INT            NOT NULL,
    ativo          TINYINT(1)     NOT NULL DEFAULT 1,
    CONSTRAINT pk_produtos PRIMARY KEY (id),
    CONSTRAINT uk_produtos_codigo_barras UNIQUE (codigo_barras),
    CONSTRAINT fk_produtos_categoria FOREIGN KEY (categoria_id)
        REFERENCES categorias (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_produtos_preco_custo CHECK (preco_custo >= 0),
    CONSTRAINT chk_produtos_preco_venda CHECK (preco_venda >= 0),
    CONSTRAINT chk_produtos_ativo       CHECK (ativo IN (0,1))
) ENGINE = InnoDB;

-- 9. vendas: cabeçalho financeiro das vendas do PDV
CREATE TABLE vendas (
    id               INT            NOT NULL AUTO_INCREMENT,
    cliente_id       INT            NULL,               -- NULL = venda rápida (consumidor final)
    usuario_id       INT            NOT NULL,
    data_venda       DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_bruto      DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    desconto_total   DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    valor_total      DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    forma_pagamento  ENUM('DINHEIRO','PIX','CARTAO_DEBITO','CARTAO_CREDITO') NOT NULL,
    status           ENUM('CONCLUIDA','CANCELADA') NOT NULL DEFAULT 'CONCLUIDA',
    CONSTRAINT pk_vendas PRIMARY KEY (id),
    CONSTRAINT fk_vendas_cliente FOREIGN KEY (cliente_id)
        REFERENCES clientes (id) ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT fk_vendas_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_vendas_valores CHECK (valor_bruto >= 0 AND desconto_total >= 0 AND valor_total >= 0)
) ENGINE = InnoDB;

-- 10. pedidos_compra: ordens de reposição aos fornecedores
CREATE TABLE pedidos_compra (
    id                      INT            NOT NULL AUTO_INCREMENT,
    fornecedor_id           INT            NOT NULL,
    usuario_id              INT            NOT NULL,
    data_pedido             DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_previsao_entrega   DATE           NULL,
    valor_total             DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    status                  ENUM('ABERTO','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'ABERTO',
    CONSTRAINT pk_pedidos_compra PRIMARY KEY (id),
    CONSTRAINT fk_pedidos_compra_fornecedor FOREIGN KEY (fornecedor_id)
        REFERENCES fornecedores (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_pedidos_compra_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_pedidos_compra_valor CHECK (valor_total >= 0)
) ENGINE = InnoDB;

-- =====================================================================
-- ETAPA 3 - Estoque, auditoria e relacionamentos N:N
-- =====================================================================

-- 7. estoque: saldo físico atual (1:1 com produtos)
CREATE TABLE estoque (
    id                  INT          NOT NULL AUTO_INCREMENT,
    produto_id          INT          NOT NULL,
    quantidade_atual    INT          NOT NULL DEFAULT 0,
    estoque_minimo      INT          NOT NULL DEFAULT 5,
    localizacao         VARCHAR(50)  NULL,
    ultima_atualizacao  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT pk_estoque PRIMARY KEY (id),
    CONSTRAINT uk_estoque_produto UNIQUE (produto_id),          -- garante o 1:1
    CONSTRAINT fk_estoque_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_estoque_quantidade CHECK (quantidade_atual >= 0),
    CONSTRAINT chk_estoque_minimo     CHECK (estoque_minimo >= 0)
) ENGINE = InnoDB;

-- 8. movimentacoes_estoque: histórico auditável de entradas, saídas e ajustes
CREATE TABLE movimentacoes_estoque (
    id                 INT           NOT NULL AUTO_INCREMENT,
    produto_id         INT           NOT NULL,
    usuario_id         INT           NOT NULL,
    tipo_movimentacao  ENUM('ENTRADA','SAIDA','AJUSTE') NOT NULL,
    quantidade         INT           NOT NULL,
    motivo             VARCHAR(200)  NOT NULL,
    data_movimentacao  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_movimentacoes_estoque PRIMARY KEY (id),
    CONSTRAINT fk_movimentacoes_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_movimentacoes_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuarios (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_movimentacoes_quantidade CHECK (quantidade > 0),
    CONSTRAINT chk_movimentacoes_motivo     CHECK (CHAR_LENGTH(TRIM(motivo)) > 0)
) ENGINE = InnoDB;

-- 11. fornecedor_produto (N:N): quais fornecedores vendem quais produtos
CREATE TABLE fornecedor_produto (
    fornecedor_id            INT            NOT NULL,
    produto_id               INT            NOT NULL,
    codigo_sku_fornecedor    VARCHAR(50)    NULL,
    preco_custo_fornecedor   DECIMAL(10,2)  NOT NULL,
    prazo_entrega_dias       INT            NULL DEFAULT 5,
    CONSTRAINT pk_fornecedor_produto PRIMARY KEY (fornecedor_id, produto_id),
    CONSTRAINT fk_fornecedor_produto_fornecedor FOREIGN KEY (fornecedor_id)
        REFERENCES fornecedores (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_fornecedor_produto_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_fornecedor_produto_preco CHECK (preco_custo_fornecedor >= 0),
    CONSTRAINT chk_fornecedor_produto_prazo CHECK (prazo_entrega_dias >= 0)
) ENGINE = InnoDB;

-- 12. promocao_produto (N:N): produtos incluídos em cada campanha
CREATE TABLE promocao_produto (
    promocao_id          INT            NOT NULL,
    produto_id           INT            NOT NULL,
    percentual_desconto  DECIMAL(5,2)   NOT NULL,
    preco_promocional    DECIMAL(10,2)  NOT NULL,
    CONSTRAINT pk_promocao_produto PRIMARY KEY (promocao_id, produto_id),
    CONSTRAINT fk_promocao_produto_promocao FOREIGN KEY (promocao_id)
        REFERENCES promocoes (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_promocao_produto_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_promocao_produto_percentual CHECK (percentual_desconto > 0 AND percentual_desconto <= 100),
    CONSTRAINT chk_promocao_produto_preco      CHECK (preco_promocional >= 0)
) ENGINE = InnoDB;

-- 13. itens_venda (N:N): produtos de cada venda, com preço congelado
CREATE TABLE itens_venda (
    id              INT            NOT NULL AUTO_INCREMENT,
    venda_id        INT            NOT NULL,
    produto_id      INT            NOT NULL,
    quantidade      INT            NOT NULL,
    preco_unitario  DECIMAL(10,2)  NOT NULL,          -- preço praticado (já com promoção, se houver)
    desconto_item   DECIMAL(10,2)  NOT NULL DEFAULT 0.00,
    subtotal        DECIMAL(10,2)  NOT NULL,          -- (quantidade * preco_unitario) - desconto_item
    CONSTRAINT pk_itens_venda PRIMARY KEY (id),
    CONSTRAINT fk_itens_venda_venda FOREIGN KEY (venda_id)
        REFERENCES vendas (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_itens_venda_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_itens_venda_quantidade CHECK (quantidade > 0),
    CONSTRAINT chk_itens_venda_preco      CHECK (preco_unitario >= 0),
    CONSTRAINT chk_itens_venda_desconto   CHECK (desconto_item >= 0),
    CONSTRAINT chk_itens_venda_subtotal   CHECK (subtotal >= 0)
) ENGINE = InnoDB;

-- 14. itens_pedido_compra (N:N): produtos de cada pedido de compra
CREATE TABLE itens_pedido_compra (
    id                 INT            NOT NULL AUTO_INCREMENT,
    pedido_compra_id   INT            NOT NULL,
    produto_id         INT            NOT NULL,
    quantidade         INT            NOT NULL,
    custo_unitario     DECIMAL(10,2)  NOT NULL,
    subtotal           DECIMAL(10,2)  NOT NULL,       -- quantidade * custo_unitario
    CONSTRAINT pk_itens_pedido_compra PRIMARY KEY (id),
    CONSTRAINT fk_itens_pedido_compra_pedido FOREIGN KEY (pedido_compra_id)
        REFERENCES pedidos_compra (id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_itens_pedido_compra_produto FOREIGN KEY (produto_id)
        REFERENCES produtos (id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_itens_pedido_compra_quantidade CHECK (quantidade > 0),
    CONSTRAINT chk_itens_pedido_compra_custo      CHECK (custo_unitario >= 0),
    CONSTRAINT chk_itens_pedido_compra_subtotal   CHECK (subtotal >= 0)
) ENGINE = InnoDB;

-- =====================================================================
-- ETAPA 4 - Índices de pesquisa
-- (as FKs já recebem índice automático do InnoDB)
-- =====================================================================

CREATE INDEX idx_produtos_nome  ON produtos (nome);
CREATE INDEX idx_clientes_nome  ON clientes (nome);
CREATE INDEX idx_vendas_data    ON vendas (data_venda);
