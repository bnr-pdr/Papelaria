<div align="center">

# 🖥️ Documentação das Telas e Formulários (`Windows Forms`)

**Guia funcional dos 13 formulários da interface gráfica (UI), fluxo de navegação e integração com a camada DAO.**

![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Formulários](https://img.shields.io/badge/Telas-13%20Formulários-239120?style=for-the-badge)

[⬅️ Voltar para a Página Principal](../../../../README.md) | [🗄️ Ver Banco de Dados](../../../docs/database/README.md)

</div>

---

## 🔄 Fluxo de Navegação do Sistema

A interface gráfica herda padrões visuais unificados (`UI/FormBase.cs`, `UI/Tema.cs` e `UI/Navegador.cs`) e organiza as 13 telas em módulos lógicos:

```text
[ FrmLogin ] ──(Autenticação SHA-256 + Sessao)──► [ FrmPrincipal (Dashboard) ]
                                                           │
        ┌──────────────────────────┬───────────────────────┴──────────────────────────┐
        ▼                          ▼                                                  ▼
 📁 Cadastros/              📁 Operacoes/                                      📁 Relatorios/
  ├─ FrmCategorias           ├─ FrmPDV (Atalho F2 — Baixa Estoque)              └─ FrmRelatorios
  ├─ FrmClientes             ├─ FrmFornecedoresCompras
  ├─ FrmProdutos             ├─ FrmNovoPedidoCompra
  ├─ FrmProdutosFornecedor   └─ FrmMovimentacao
  ├─ FrmPromocoes
  └─ FrmUsuarios (ADMIN)
```

---

## 📋 Detalhamento dos Formulários por Módulo

### 🏠 Telas Principais (Raiz de `Forms/`)

| Formulário | Arquivo | Responsabilidade e Funcionamento |
| :--- | :--- | :--- |
| **Login** | `FrmLogin.cs` | Autentica o operador via `UsuarioDAO`, validando o *hash* `SHA-256` da senha e verificando se o usuário está ativo. Ao autenticar, inicializa `Util/Sessao.cs` e abre o painel principal. |
| **Painel Principal** | `FrmPrincipal.cs` | Dashboard central do sistema. Exibe KPIs em tempo real (como faturamento do dia via `VendaDAO.FaturamentoHoje()` e alertas de estoque mínimo), menu de navegação e atalho rápido **`F2`** para abrir o PDV. |

---

### 📁 Módulo de Cadastros (`Forms/Cadastros/`)

| Formulário | Arquivo | Responsabilidade e Funcionamento |
| :--- | :--- | :--- |
| **Categorias** | `Cadastros/FrmCategorias.cs` | CRUD completo de categorias de produtos (`CategoriaDAO`), permitindo organizar o catálogo por departamentos. |
| **Clientes** | `Cadastros/FrmClientes.cs` | Cadastro, pesquisa, edição e remoção de clientes (`ClienteDAO`) com validação de CPF/CNPJ único e dados de contato. |
| **Produtos** | `Cadastros/FrmProdutos.cs` | Gestão completa do catálogo (`ProdutoDAO` + `EstoqueDAO`), incluindo código de barras, marca, preços de custo/venda, saldo inicial, estoque mínimo e localização física. |
| **Produtos por Fornecedor** | `Cadastros/FrmProdutosFornecedor.cs` | Gerencia o vínculo `N:N` (`fornecedor_produto`), associando produtos a um fornecedor com seu código SKU, preço de custo acordado e prazo médio de entrega. |
| **Promoções** | `Cadastros/FrmPromocoes.cs` | Criação de campanhas promocionais (`PromocaoDAO`) com período de vigência e seleção dos produtos participantes (`promocao_produto`) com cálculo de desconto percentual. |
| **Usuários** | `Cadastros/FrmUsuarios.cs` | **Acesso restrito ao perfil `ADMIN`.** Permite cadastrar novos operadores, definir perfis (`ADMIN`, `VENDEDOR`, `ESTOQUISTA`), ativar/bloquear acesso e redefinir senhas com geração automática de *hash* `SHA-256`. |

---

### 📁 Módulo de Operações (`Forms/Operacoes/`)

| Formulário | Arquivo | Responsabilidade e Funcionamento |
| :--- | :--- | :--- |
| **Frente de Caixa (PDV)** | `Operacoes/FrmPDV.cs` | Executa vendas rápidas no balcão (venda avulsa ou vinculada a cliente). Valida saldo disponível em estoque, aplica descontos promocionais ativos, calcula totais por forma de pagamento (`DINHEIRO`, `PIX`, `CARTAO_DEBITO`, `CARTAO_CREDITO`), grava `vendas` + `itens_venda` e realiza a baixa automática em `estoque` e `movimentacoes_estoque`. |
| **Fornecedores e Compras** | `Operacoes/FrmFornecedoresCompras.cs` | Gerencia o cadastro de empresas fornecedoras (`FornecedorDAO`) e lista os pedidos de compra realizados, permitindo acompanhar status (`ABERTO`, `RECEBIDO`, `CANCELADO`) e confirmar recebimentos. |
| **Novo Pedido de Compra** | `Operacoes/FrmNovoPedidoCompra.cs` | Interface para montagem de uma nova ordem de reposição (`PedidoCompraDAO`), adicionando itens, quantidades e custos unitários com totalização automática. |
| **Movimentação de Estoque** | `Operacoes/FrmMovimentacao.cs` | Permite registrar entradas, saídas manuais e ajustes de inventário (`EstoqueDAO`), exigindo justificativa (`motivo`) e gravando a auditoria vinculada ao usuário logado em `movimentacoes_estoque`. |

---

### 📁 Módulo de Relatórios (`Forms/Relatorios/`)

| Formulário | Arquivo | Responsabilidade e Funcionamento |
| :--- | :--- | :--- |
| **Relatórios Gerenciais** | `Relatorios/FrmRelatorios.cs` | Consolida consultas analíticas de vendas por período (com totalização de faturamento), desempenho de produtos e histórico de movimentações para apoio à tomada de decisão. |

---

## 🛡️ Padrões de Arquitetura na Camada de Interface

* **Herança Visual (`FormBase` & `Tema`):** Padronização de cores, fontes, botões e cabeçalhos em todas as telas do sistema.
* **Comunicação Desacoplada:** Nenhum formulário contém instruções SQL diretas; toda persistência passa exclusivamente pelas classes `DAO` com parâmetros seguros e tratamento de exceções (`Dialogo.cs`).
