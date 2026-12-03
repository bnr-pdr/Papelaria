<div align="center">

# 🗄️ Documentação do Banco de Dados (`papelaria_db`)

**Modelagem relacional, configuração de conexão local e dicionário completo das 14 tabelas em MySQL.**

![MySQL](https://img.shields.io/badge/MySQL%208.0%2B-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Engine](https://img.shields.io/badge/Engine-InnoDB%20%7C%20utf8mb4-00758F?style=for-the-badge)
![Tabelas](https://img.shields.io/badge/Tabelas-14%20Entidades-239120?style=for-the-badge)

[⬅️ Voltar para a Página Principal](../../../README.md) | [🖥️ Ver Formulários](../../src/PapelariaSystem/Forms/README.md)

</div>

---

## 🔌 Configuração e Credenciais de Conexão Local

O sistema utiliza um servidor **MySQL hospedado localmente** (`localhost`). Como se trata de um ambiente acadêmico e de execução exclusivamente local (sem exposição em nuvem), os parâmetros padrão configurados na classe `DAO/Conexao.cs` são mantidos explícitos para facilitar a implantação e avaliação:

| Parâmetro | Valor Configurado | Descrição |
| :--- | :--- | :--- |
| **Server / Host** | `localhost` | Instância local do servidor MySQL |
| **Port** | `3306` | Porta padrão de comunicação TCP/IP do MySQL |
| **Database** | `papelaria_db` | Nome do banco de dados principal do sistema |
| **User ID** | `root` | Usuário administrador local do MySQL |
| **Password** | `Uninove10` | Senha configurada na *connection string* padrão (`DAO/Conexao.cs`) |
| **CharSet** | `utf8mb4` | Suporte completo a acentuação e caracteres Unicode |

### String de Conexão Padrão (`DAO/Conexao.cs`)
```csharp
private const string StrPadrao =
    "Server=localhost;Port=3306;Database=papelaria_db;Uid=root;Pwd=Uninove10;CharSet=utf8mb4;";
```

> **Nota de flexibilidade:** A classe `Conexao.cs` também permite sobrescrever essa string sem recompilar o código, seja definindo a variável de ambiente `PAPELARIA_MYSQL` ou criando um arquivo `conexao.txt` junto ao executável (baseado em `conexao.exemplo.txt`).

---

## 📂 Scripts SQL Disponíveis nesta Pasta

* [`01_create_schema.sql`](./01_create_schema.sql) — Criação completa do banco `papelaria_db`, das 14 tabelas, chaves primárias/estrangeiras, restrições `CHECK` e índices de busca.
* [`02_seed_data.sql`](./02_seed_data.sql) — Massa inicial de dados (usuários com senha `SHA-256`, categorias, produtos, estoque, clientes, fornecedores e promoções) para testes imediatos.
* [`03_testes_restricoes.sql`](./03_testes_restricoes.sql) — Roteiro de validação das regras de integridade, chaves estrangeiras e restrições do banco.
* [`decisoes_modelagem.md`](./decisoes_modelagem.md) — Justificativas técnicas das decisões de normalização e modelagem relacional.

---

## 🔐 Segurança e Integridade dos Dados

* **Criptografia de Senhas (`SHA-256`):** As senhas dos operadores na tabela `usuarios` são armazenadas exclusivamente como *hash* hexadecimal de 64 caracteres (`senha_hash`), nunca em texto puro.
* **Prevenção contra SQL Injection:** Todas as consultas e comandos na camada `DAO` utilizam parâmetros tipados (`MySqlParameter` via `Conexao.P(...)`).
* **Integridade Referencial e Regras de Domínio:** Uso de `FOREIGN KEY` com políticas explícitas (`RESTRICT`, `CASCADE`, `SET NULL`) e cláusulas `CHECK` impedindo saldos negativos ou datas inválidas.

---

## 📊 Dicionário das 14 Tabelas (`papelaria_db`)

O banco `papelaria_db` é estruturado em **14 tabelas**, organizadas em 4 etapas de dependência:

### 1. Tabelas Base (Cadastros Principais e Acesso)

| # | Tabela | Finalidade | Colunas Principais |
| :---: | :--- | :--- | :--- |
| 1 | **`usuarios`** | Operadores do sistema e controle de perfil de acesso (`ADMIN`, `VENDEDOR`, `ESTOQUISTA`). | `id` (PK), `nome`, `login` (UK), `senha_hash` (SHA-256), `perfil`, `ativo`, `criado_em` |
| 2 | **`clientes`** | Cadastro de clientes pessoas físicas e jurídicas para vínculo nas vendas. | `id` (PK), `nome`, `cpf_cnpj` (UK), `telefone`, `email`, `endereco`, `criado_em` |
| 3 | **`categorias`** | Classificação departamental dos itens comercializados pela papelaria. | `id` (PK), `nome` (UK), `descricao` |
| 4 | **`fornecedores`** | Distribuidoras e fabricantes parceiros para reposição de mercadorias. | `id` (PK), `razao_social`, `nome_fantasia`, `cnpj` (UK), `telefone`, `email`, `contato_responsavel` |
| 5 | **`promocoes`** | Campanhas promocionais com período de vigência (`data_inicio` e `data_fim`). | `id` (PK), `nome`, `descricao`, `data_inicio`, `data_fim`, `ativa` |

### 2. Núcleo Operacional (Catálogo, Vendas e Compras)

| # | Tabela | Finalidade | Colunas Principais |
| :---: | :--- | :--- | :--- |
| 6 | **`produtos`** | Catálogo central de mercadorias, código de barras e preços de custo/venda. | `id` (PK), `codigo_barras` (UK), `nome`, `descricao`, `marca`, `preco_custo`, `preco_venda`, `categoria_id` (FK), `ativo` |
| 7 | **`vendas`** | Cabeçalho financeiro das vendas realizadas no PDV (`DINHEIRO`, `PIX`, `CARTAO_DEBITO`, `CARTAO_CREDITO`). | `id` (PK), `cliente_id` (FK, opcional), `usuario_id` (FK), `data_venda`, `valor_bruto`, `desconto_total`, `valor_total`, `forma_pagamento`, `status` |
| 8 | **`pedidos_compra`** | Ordens de compra emitidas aos fornecedores (`ABERTO`, `RECEBIDO`, `CANCELADO`). | `id` (PK), `fornecedor_id` (FK), `usuario_id` (FK), `data_pedido`, `data_previsao_entrega`, `valor_total`, `status` |

### 3. Controle de Estoque e Auditoria

| # | Tabela | Finalidade | Colunas Principais |
| :---: | :--- | :--- | :--- |
| 9 | **`estoque`** | Saldo físico atual (`1:1` com `produtos`), estoque mínimo para alertas e localização na loja. | `id` (PK), `produto_id` (PK/UK/FK), `quantidade_atual`, `estoque_minimo`, `localizacao`, `ultima_atualizacao` |
| 10 | **`movimentacoes_estoque`** | Histórico auditável de todas as entradas (`ENTRADA`), saídas (`SAIDA`) e acertos (`AJUSTE`). | `id` (PK), `produto_id` (FK), `usuario_id` (FK), `tipo_movimentacao`, `quantidade`, `motivo`, `data_movimentacao` |

### 4. Tabelas Associativas (Relacionamentos N:N)

| # | Tabela | Relacionamento | Finalidade e Colunas Principais |
| :---: | :--- | :--- | :--- |
| 11 | **`fornecedor_produto`** | `fornecedores` ↔ `produtos` | Vincula fornecedores aos produtos fornecidos (`fornecedor_id`, `produto_id`, `codigo_sku_fornecedor`, `preco_custo_fornecedor`, `prazo_entrega_dias`). |
| 12 | **`promocao_produto`** | `promocoes` ↔ `produtos` | Define os itens participantes de cada campanha (`promocao_id`, `produto_id`, `percentual_desconto`, `preco_promocional`). |
| 13 | **`itens_venda`** | `vendas` ↔ `produtos` | Registra cada item vendido com preço congelado no momento da venda (`id`, `venda_id`, `produto_id`, `quantidade`, `preco_unitario`, `desconto_item`, `subtotal`). |
| 14 | **`itens_pedido_compra`** | `pedidos_compra` ↔ `produtos` | Registra os itens solicitados em cada ordem de compra (`id`, `pedido_compra_id`, `produto_id`, `quantidade`, `custo_unitario`, `subtotal`). |
