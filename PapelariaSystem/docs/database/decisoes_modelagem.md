# Decisões de Modelagem — `papelaria_db`

Sistema de Gerenciamento de Papelaria · C# Windows Forms + MySQL

Este documento registra **por que** o banco foi modelado do jeito que está: quais alternativas foram consideradas, o que se ganha e o que se perde com cada escolha. A estrutura completa (tipos, tamanhos, restrições de cada coluna) está no dicionário de dados da especificação técnica e no script `01_create_schema.sql`.

---

## 1. Visão geral

| Item | Valor |
|---|---|
| SGBD | MySQL 8.0.16 ou superior |
| Engine | InnoDB em todas as tabelas |
| Charset | `utf8mb4` / `utf8mb4_unicode_ci` |
| Tabelas | 14 |
| Relacionamentos N:N | 4 (`itens_venda`, `itens_pedido_compra`, `fornecedor_produto`, `promocao_produto`) |
| Scripts | `01_create_schema.sql` (estrutura) · `02_seed_data.sql` (massa de teste) · `03_testes_restricoes.sql` (validação) |

As tabelas estão organizadas em quatro domínios:

| Domínio | Tabelas |
|---|---|
| Acesso & Pessoas | `usuarios`, `clientes` |
| Catálogo & Estoque | `categorias`, `produtos`, `estoque`, `movimentacoes_estoque` |
| Compras & Fornecedores | `fornecedores`, `fornecedor_produto`, `pedidos_compra`, `itens_pedido_compra` |
| Vendas & Promoções | `promocoes`, `promocao_produto`, `vendas`, `itens_venda` |

### Diagrama de relacionamentos

```mermaid
erDiagram
    categorias      ||--o{ produtos              : classifica
    produtos        ||--|| estoque               : "tem saldo em"
    produtos        ||--o{ movimentacoes_estoque : "é movimentado em"
    usuarios        ||--o{ movimentacoes_estoque : registra
    usuarios        ||--o{ vendas                : registra
    clientes        |o--o{ vendas                : realiza
    vendas          ||--|{ itens_venda           : contém
    produtos        ||--o{ itens_venda           : "é vendido em"
    usuarios        ||--o{ pedidos_compra        : emite
    fornecedores    ||--o{ pedidos_compra        : recebe
    pedidos_compra  ||--|{ itens_pedido_compra   : contém
    produtos        ||--o{ itens_pedido_compra   : "é comprado em"
    fornecedores    ||--o{ fornecedor_produto    : fornece
    produtos        ||--o{ fornecedor_produto    : "é fornecido por"
    promocoes       ||--o{ promocao_produto      : inclui
    produtos        ||--o{ promocao_produto      : "participa de"
```

Leitura: `||` = exatamente um · `|o` = zero ou um · `o{` = zero ou muitos · `|{` = um ou muitos.

---

## 2. Padrões técnicos

**D1. MySQL 8.0.16+ com InnoDB.**
InnoDB é a única engine do MySQL que aplica chaves estrangeiras e transações, e as duas coisas são obrigatórias no projeto. A versão mínima é 8.0.16 porque antes dela o MySQL aceita a sintaxe `CHECK`, mas ignora a regra sem avisar.

**D2. `utf8mb4` em vez de `utf8`.**
No MySQL, `utf8` só guarda até 3 bytes por caractere e falha com alguns símbolos. `utf8mb4` é o UTF-8 completo e garante acentuação em português sem surpresas.

**D3. Nomes em `snake_case`, tabelas no plural, FKs como `<tabela_no_singular>_id`.**
Um padrão único torna o SQL previsível para quem escreve o DAO: sabendo o nome da tabela, sabe-se o nome da chave estrangeira. As constraints também têm nome (`pk_`, `fk_`, `uk_`, `chk_`), o que deixa as mensagens de erro legíveis no tratamento de exceções do C#.

**D4. Chave primária substituta (`id INT AUTO_INCREMENT`) em vez de chave natural.**
CPF, CNPJ, login e código de barras poderiam ser chave primária, mas podem ser digitados errado e corrigidos depois, e corrigir uma PK exige atualizar todas as tabelas que apontam para ela. Com um `id` numérico, a identidade do registro nunca muda, os joins comparam inteiros em vez de texto e os identificadores naturais continuam protegidos por `UNIQUE`.

**D5. `DECIMAL(10,2)` para dinheiro.**
`FLOAT` e `DOUBLE` guardam aproximações binárias (0,1 + 0,2 ≠ 0,3), o que gera centavos errados em somas. `DECIMAL` guarda o valor exato. Do lado do C#, os valores correspondem ao tipo `decimal`.

---

## 3. Decisões de estrutura

**D6. Estoque em tabela própria (1:1 com `produtos`) mais um histórico de movimentações.**
A alternativa seria uma coluna `quantidade` dentro de `produtos`. A separação foi escolhida porque:
- cadastro e saldo mudam em momentos diferentes e por perfis diferentes (o administrador edita o produto, as vendas e o estoquista mexem no saldo);
- `movimentacoes_estoque` registra quem mexeu, quando, quanto e por quê, o que permite auditar qualquer saldo.

O saldo em `estoque.quantidade_atual` é, tecnicamente, uma informação derivada (é a soma das movimentações). Ele é mantido de propósito, porque recalcular a soma a cada consulta ficaria mais lento conforme o histórico cresce. A consistência entre os dois é garantida porque toda alteração de saldo acontece **na mesma transação** que grava a movimentação. O `02_seed_data.sql` termina com uma consulta que confere saldo × movimentações.

**D7. O registro em `estoque` é criado pelo DAO, não por trigger.**
Todo produto precisa de uma linha em `estoque`. Foi escolhido fazer isso no C#, dentro de uma transação (insere produto → insere estoque → `COMMIT`), em vez de um trigger no banco. Assim a regra fica visível no código da camada DAO, pode ser testada e não acontece "por baixo dos panos". Consequência: **ninguém deve inserir em `produtos` fora desse fluxo**.

**D8. Tabelas associativas: PK composta ou `id` próprio.**
- `fornecedor_produto` e `promocao_produto` usam **PK composta** (`fornecedor_id, produto_id` e `promocao_id, produto_id`). Um mesmo par só pode existir uma vez: um fornecedor tem um único preço negociado para um produto, e um produto entra uma única vez em cada campanha. A própria chave impede a duplicidade.
- `itens_venda` e `itens_pedido_compra` usam **`id` próprio** mais as duas FKs. Cada linha do item tem vida própria (o DAO altera ou remove uma linha específica) e um `id` simples facilita isso. Agrupar o mesmo produto em uma única linha é responsabilidade do carrinho do PDV.

**D9. Preço congelado nos itens.**
`itens_venda.preco_unitario` e `itens_pedido_compra.custo_unitario` copiam o preço no momento da operação. **Isso não é redundância:** é um fato histórico diferente do preço atual do produto. Se o `preco_venda` subir amanhã, as vendas de hoje continuam com o valor que o cliente realmente pagou.

**D10. Totais armazenados (`subtotal`, `valor_bruto`, `desconto_total`, `valor_total`).**
São valores calculáveis a partir dos itens e, portanto, uma desnormalização controlada. Foram mantidos porque:
- representam o valor fechado da operação (o que foi cobrado), que não deve mudar;
- tornam os relatórios de faturamento simples e rápidos.

Regra: o C# calcula os totais e grava cabeçalho e itens **na mesma transação**. As fórmulas são:
`subtotal = quantidade × preco_unitario − desconto_item` · `valor_bruto = Σ(quantidade × preco_unitario)` · `desconto_total = Σ desconto_item` · `valor_total = valor_bruto − desconto_total`.

**D11. Promoções: percentual e preço promocional na mesma linha.**
`promocao_produto` guarda `percentual_desconto` e `preco_promocional`. O preço promocional é derivado (`preco_venda × (1 − percentual/100)`) e é a única redundância com risco real de inconsistência: se o `preco_venda` do produto mudar durante a campanha, o preço promocional fica desatualizado. Ele foi mantido porque é o valor que o PDV aplica diretamente, sem precisar recalcular.
**Regra de manutenção:** ao alterar o `preco_venda` de um produto que está em promoção vigente, o sistema deve recalcular o `preco_promocional`. Se o produto estiver em mais de uma promoção vigente ao mesmo tempo, o PDV aplica o menor preço.

**D12. Cliente opcional na venda.**
`vendas.cliente_id` aceita `NULL` para a venda rápida de balcão (consumidor que não quer se identificar), que é a situação mais comum em uma papelaria.

**D13. `ENUM` para domínios pequenos e fixos.**
`perfil`, `status`, `forma_pagamento` e `tipo_movimentacao` são `ENUM`, e não tabelas próprias. Esses conjuntos são pequenos, mudam raramente e estão ligados à lógica do código (o C# decide quais telas liberar conforme o perfil, por exemplo). O `ENUM` impede valores inválidos sem precisar de mais um join. O custo é que adicionar um valor novo exige `ALTER TABLE`, o que é aceitável para listas que quase nunca mudam.

**D14. `cpf_cnpj` em uma única coluna, formatada.**
Um cliente pode ser pessoa física ou jurídica. Uma coluna `VARCHAR(18)` guarda os dois formatos (`000.000.000-00` e `00.000.000/0000-00`) e o `UNIQUE` vale para ambos. O formato é padronizado pela aplicação antes de gravar; caso contrário, o mesmo documento com e sem pontuação seria aceito duas vezes.

**D15. Endereço do cliente em um campo único.**
Uma tabela `enderecos` com logradouro, número, bairro e CEP seria mais normalizada. Como o sistema só usa o endereço para exibição (não há busca por bairro nem cálculo de frete), o campo único atende ao escopo com menos complexidade. Se esse uso surgir, a evolução natural é criar a tabela `enderecos` (ver seção 7).

---

## 4. Integridade referencial

| Política | Onde | Por quê |
|---|---|---|
| `ON DELETE RESTRICT` | `categorias → produtos`, `produtos → itens_venda`, `produtos → itens_pedido_compra`, `produtos → movimentacoes_estoque`, `usuarios → vendas`, `usuarios → pedidos_compra`, `usuarios → movimentacoes_estoque`, `fornecedores → pedidos_compra` | Protege o histórico: não é possível apagar uma categoria com produtos, nem um produto ou usuário que já participou de uma venda. |
| `ON DELETE CASCADE` | `fornecedor_produto`, `promocao_produto`, `estoque`, `itens_venda` (via venda), `itens_pedido_compra` (via pedido) | São registros dependentes, que não fazem sentido sem o "dono". Se a linha principal sai, eles saem junto. |
| `ON DELETE SET NULL` | `vendas.cliente_id` | Excluir um cliente não pode apagar o faturamento. A venda permanece, sem cliente associado. |
| `ON UPDATE CASCADE` | Todas as FKs | Por garantia. Na prática, os `id` nunca são alterados (D4). |

**D16. Exclusão lógica em vez de `DELETE`.**
`usuarios`, `produtos` e `promocoes` têm a coluna `ativo`/`ativa`. Como o `RESTRICT` impede apagar registros com histórico, o caminho normal da aplicação é **desativar**: um funcionário desligado não consegue mais logar e um produto fora de linha some do PDV, mas os dois continuam aparecendo nas vendas antigas. Vendas também não são apagadas: mudam para `status = 'CANCELADA'`.

**D17. Validação em duas camadas.**
O C# valida campos obrigatórios e formatos para dar mensagens amigáveis ao usuário. O banco repete as regras essenciais com `NOT NULL`, `UNIQUE`, `CHECK` e FKs, como última barreira: mesmo que um erro escape da tela, ou alguém grave direto pelo Workbench, não entra estoque negativo, preço negativo, desconto acima de 100% nem promoção que termina antes de começar. O script `03_testes_restricoes.sql` comprova cada uma dessas regras.

---

## 5. Normalização

| Forma normal | Situação |
|---|---|
| **1FN** (valores atômicos, sem grupos repetidos) | Atendida. Os itens de venda e de pedido estão em tabelas próprias, nunca em listas dentro de uma coluna. A única ressalva consciente é o endereço em campo único (D15). |
| **2FN** (nenhum atributo depende de só parte da chave) | Atendida. Nas tabelas com PK composta, os atributos dependem do par inteiro: `preco_custo_fornecedor` é o preço *daquele fornecedor* para *aquele produto*; `percentual_desconto` é o desconto *daquele produto* *naquela campanha*. |
| **3FN** (nenhum atributo depende de outro atributo não-chave) | Atendida. Por exemplo, `produtos` guarda `categoria_id`, e não o nome da categoria; `vendas` guarda `cliente_id`, e não o nome ou o CPF do cliente. |

As exceções são **desnormalizações controladas e documentadas**, cada uma com motivo e regra de consistência: saldo em `estoque` (D6), totais de venda e pedido (D10) e preço promocional (D11). O preço congelado nos itens (D9) não é exceção, porque é um dado histórico distinto do preço atual.

---

## 6. Transações (operações críticas)

Toda operação que grava em mais de uma tabela roda em uma única transação. Se qualquer passo falhar, o `ROLLBACK` desfaz tudo e o financeiro nunca fica diferente do estoque físico.

### 6.1 Finalizar venda

```
START TRANSACTION
  1. INSERT INTO vendas (...)                       -> obtém o id da venda
  2. para cada item do carrinho:
       INSERT INTO itens_venda (...)
       UPDATE estoque
          SET quantidade_atual = quantidade_atual - @qtd
        WHERE produto_id = @produto AND quantidade_atual >= @qtd
       -- se 0 linhas afetadas: saldo insuficiente -> ROLLBACK
       INSERT INTO movimentacoes_estoque (... 'SAIDA', 'Venda #<id>')
COMMIT
```

**Por que conferir o saldo dentro do próprio `UPDATE`?** Se o sistema fizesse primeiro um `SELECT` para ver o saldo e depois o `UPDATE`, dois caixas vendendo a última unidade ao mesmo tempo poderiam ambos ver "1 disponível". Com a condição no `WHERE`, o banco faz a verificação e a baixa em uma única operação: o segundo caixa recebe 0 linhas afetadas e a venda dele é desfeita. O `CHECK (quantidade_atual >= 0)` é uma segunda proteção.

### 6.2 Receber pedido de compra

```
START TRANSACTION
  1. UPDATE pedidos_compra SET status = 'RECEBIDO'
      WHERE id = @pedido AND status = 'ABERTO'
     -- se 0 linhas afetadas: pedido já recebido/cancelado -> ROLLBACK
  2. para cada item do pedido:
       UPDATE estoque SET quantidade_atual = quantidade_atual + @qtd WHERE produto_id = @produto
       INSERT INTO movimentacoes_estoque (... 'ENTRADA', 'Compra #<id>')
COMMIT
```

A condição `status = 'ABERTO'` impede que o mesmo pedido dê entrada duas vezes (por exemplo, com um clique duplo no botão).

### 6.3 Cadastrar produto

```
START TRANSACTION
  1. INSERT INTO produtos (...)
  2. INSERT INTO estoque (produto_id, quantidade_atual, estoque_minimo, ...) VALUES (@novo_id, 0, ...)
COMMIT
```

### 6.4 Cancelar venda

```
START TRANSACTION
  1. UPDATE vendas SET status = 'CANCELADA' WHERE id = @venda AND status = 'CONCLUIDA'
  2. para cada item da venda:
       UPDATE estoque SET quantidade_atual = quantidade_atual + @qtd WHERE produto_id = @produto
       INSERT INTO movimentacoes_estoque (... 'ENTRADA', 'Cancelamento venda #<id>')
COMMIT
```

Todos os comandos usam **parâmetros** (`@qtd`, `@produto`...) no `MySqlCommand`, nunca concatenação de texto, o que previne SQL Injection.

---

## 7. Escalabilidade e manutenção

**O que já está preparado:**
- **Índices** em `produtos(nome)`, `clientes(nome)` e `vendas(data_venda)`, que são os campos usados nas pesquisas das telas e nos relatórios por período. As FKs são indexadas automaticamente pelo InnoDB, o que mantém os joins rápidos.
- **Scripts versionados no GitHub.** O banco inteiro pode ser recriado do zero, em qualquer máquina, rodando três arquivos em ordem. Toda mudança de estrutura passa pelo `01_create_schema.sql` e fica registrada no histórico de commits.
- **`senha_hash VARCHAR(255)`**, embora o SHA-256 ocupe 64 caracteres. Sobra espaço para migrar para um algoritmo mais forte (bcrypt, Argon2) sem alterar a tabela.

**Evoluções previstas, caso o sistema cresça:**

| Necessidade futura | Evolução no modelo |
|---|---|
| Entrega, frete ou busca por bairro | Tabela `enderecos` (N:1 com `clientes`) |
| Pagamento dividido (parte PIX, parte cartão) | Tabela `pagamentos_venda` (1:N com `vendas`) |
| Permissões configuráveis por tela | Tabelas `perfis` e `permissoes` no lugar do `ENUM` |
| Mais de uma loja | Tabela `lojas` e `loja_id` em `estoque`, `vendas` e `pedidos_compra` |
| Histórico de movimentações muito grande | Particionamento de `movimentacoes_estoque` por ano |

---

## 8. Limitações conhecidas

- **Senha com SHA-256 sem *salt*.** Atende ao escopo acadêmico, mas em produção o recomendado é bcrypt ou Argon2, que são lentos de propósito e usam um *salt* por usuário. A coluna já comporta essa troca (seção 7).
- **Preço promocional pode ficar desatualizado** se o `preco_venda` mudar e a aplicação não recalcular (D11).
- **Nada no banco impede** o mesmo produto em duas promoções vigentes ao mesmo tempo. A regra "vale o menor preço" fica na aplicação (D11).
- **A criação do estoque depende do DAO** (D7). Um produto inserido diretamente pelo Workbench fica sem linha em `estoque` até alguém criá-la.

---

## 9. Como recriar o banco

No MySQL Workbench, abrir e executar os scripts nesta ordem:

1. `01_create_schema.sql`: **apaga** e recria o `papelaria_db` com as 14 tabelas.
2. `02_seed_data.sql`: insere a massa de teste. As consultas do final mostram os resultados esperados.
3. `03_testes_restricoes.sql`: todas as linhas do resultado devem mostrar `OK`.

Usuários de teste (senha `123456`): `admin` (ADMIN), `mariana.vendas` (VENDEDOR), `carlos.estoque` (ESTOQUISTA).
