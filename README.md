<div align="center">

# 📚 Sistema de Gestão de Papelaria (`PapelariaSystem`)

**Aplicação desktop completa para controle de vendas (PDV), estoque, clientes, fornecedores, promoções e relatórios gerenciais.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Windows Forms](https://img.shields.io/badge/.NET%20Windows%20Forms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![Status](https://img.shields.io/badge/Status-Concluído-brightgreen?style=for-the-badge)

</div>

---

## 📌 Sobre o Projeto

O **Sistema de Gestão de Papelaria (`PapelariaSystem`)** é uma solução desktop desenvolvida para automatizar a rotina operacional e administrativa de uma papelaria. O sistema centraliza desde o cadastro de clientes, produtos, categorias, fornecedores e usuários até o controle auditável de movimentações de estoque, aplicação de campanhas promocionais, frente de caixa (PDV) com baixa automática de mercadorias e emissão de relatórios.

---

## 👥 Integrantes do Grupo

| Integrante | RA |
| :--- | :--- |
| **Gustavo Pontes Rodolfo** | `924104143` |
| **Erick Monteiro do Couto** | `924204228` |
| **Vinicius Gonçalves Oliveira** | `924207717` |
| **João de Mello Mira** | `926107257` |
| **Pedro Abner Amaral de Lima Rodrigues** | `926103722` |

---

## 💻 Linguagens e Tecnologias Utilizadas

O projeto foi construído sobre uma arquitetura cliente-servidor local utilizando as seguintes linguagens e ferramentas:

| Tecnologia / Linguagem         | Papel no Projeto                                                                                                                                                                                                                                        |
| :----------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **C# (C-Sharp)**               | Linguagem principal da aplicação desktop, responsável por toda a regra de negócio, orientação a objetos (`Models`), persistência de dados (`DAO`), criptografia (`SHA-256`), componentes visuais reutilizáveis (`UI`) e eventos de interface (`Forms`). |
| **SQL (MySQL 8.0+)**           | Linguagem de definição e manipulação de dados utilizada na modelagem relacional do banco `papelaria_db` (14 tabelas, chaves estrangeiras, `CHECK` constraints, relacionamentos `1:1`, `1:N` e `N:N` e consultas parametrizadas).                        |
| **.NET / Windows Forms**       | Framework gráfico utilizado para construção das 13 interfaces de usuário (`Forms`), validações de entrada, atalhos de teclado e navegação entre módulos.                                                                                                |
| **MySql.Data (Connector/NET)** | Biblioteca ADO.NET responsável pela comunicação direta entre a camada `DAO` em C# e o servidor MySQL local.                                                                                                                                             |

---

## 🏗️ Arquitetura e Estrutura de Pastas

O código-fonte segue o padrão de arquitetura em camadas (**Models**, **DAO**, **UI/Forms** e **Util**), garantindo separação de responsabilidades e facilidade de manutenção:

```text
Papelaria/
├── 📁 PapelariaSystem/
│   ├── 📁 docs/
│   │   ├── 📁 database/              # Scripts SQL (01_create_schema, 02_seed_data, 03_testes_restricoes)
│   │   │   └── 📄 README.md          # 👉 Documentação completa do banco, 14 tabelas e senha local
│   │   ├── 📁 diagramas/             # Arquivos fonte dos diagramas MER e fluxogramas
│   │   └── 📁 images/                # Capturas de tela (screenshots) exibidas na documentação
│   └── 📁 src/
│       └── 📁 PapelariaSystem/
│           ├── 📁 DAO/               # Data Access Object (Conexao.cs e consultas SQL parametrizadas)
│           ├── 📁 Forms/             # Interfaces gráficas Windows Forms (13 telas)
│           │   ├── 📁 Cadastros/     # FrmCategorias, FrmClientes, FrmProdutos, FrmPromocoes, FrmUsuarios
│           │   ├── 📁 Operacoes/     # FrmPDV, FrmFornecedoresCompras, FrmMovimentacao, FrmNovoPedidoCompra
│           │   ├── 📁 Relatorios/    # FrmRelatorios
│           │   └── 📄 README.md      # 👉 Documentação detalhada de todas as telas e fluxos
│           ├── 📁 Models/            # Entidades do domínio (Produto, Venda, Cliente, Usuario, etc.)
│           ├── 📁 UI/                # Componentes visuais padronizados (FormBase, Tema, Navegador, Dialogo)
│           ├── 📁 Util/              # Controle de sessão do usuário autenticado (Sessao.cs)
│           ├── 📄 conexao.exemplo.txt
│           ├── 📄 PapelariaSystem.csproj
│           ├── 📄 PapelariaSystem.slnx
│           └── 📄 Program.cs
├── 📄 .gitignore
└── 📄 README.md                      # Documentação principal do repositório (você está aqui)
```

---

## 📑 Navegação da Documentação

Para explorar cada parte técnica do sistema em detalhes, acesse as páginas específicas abaixo:

- 🗄️ **[Documentação do Banco de Dados (`PapelariaSystem/docs/database/README.md`)](./PapelariaSystem/docs/database/README.md)** — Credenciais de conexão local (incluindo senha padrão), segurança (`SHA-256` e SQL parametrizado) e dicionário completo das **14 tabelas** do `papelaria_db`.
- 🖥️ **[Documentação das Telas e Formulários (`PapelariaSystem/src/PapelariaSystem/Forms/README.md`)](./PapelariaSystem/src/PapelariaSystem/Forms/README.md)** — Explicação funcional de todos os **13 formulários** (`FrmLogin`, `FrmPrincipal`, `FrmPDV`, cadastros, operações e relatórios) e integração com a camada `DAO`.

---

## ⚙️ Como Executar Localmente

### Pré-requisitos

- **Visual Studio 2022** (com carga de trabalho _Desenvolvimento para desktop com .NET_)
- **MySQL Server 8.0+** (porta padrão `3306`) e **MySQL Workbench**

### Passo a Passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/bnr-pdr/Papelaria.git
   ```
2. **Configure o Banco de Dados:**
   - Certifique-se de que o serviço do MySQL esteja ativo no Windows.
   - Execute o script [`01_create_schema.sql`](./PapelariaSystem/docs/database/01_create_schema.sql) para criar o banco `papelaria_db` e suas 14 tabelas, seguido de [`02_seed_data.sql`](./PapelariaSystem/docs/database/02_seed_data.sql) para popular os dados iniciais.
   - Verifique se a senha do usuário `root` está configurada conforme descrito em [`PapelariaSystem/docs/database/README.md`](./PapelariaSystem/docs/database/README.md).
3. **Execute a Aplicação:**
   - Abra `PapelariaSystem/src/PapelariaSystem/PapelariaSystem.slnx` (ou `.csproj`) no Visual Studio.
   - Restaure os pacotes NuGet (`MySql.Data`), caso necessário, e pressione **`F5`** para compilar e iniciar pelo `FrmLogin`.

---

## 🖼️ Demonstração das Telas

> _Adicione as capturas de tela na pasta `PapelariaSystem/docs/images/` mantendo os nomes abaixo para exibição automática._

|             Tela de Login (`FrmLogin`)              |              Painel Principal (`FrmPrincipal`)              |
| :-------------------------------------------------: | :---------------------------------------------------------: |
| ![Login](PapelariaSystem/docs/images/frm_login.PNG) | ![Principal](PapelariaSystem/docs/images/frm_principal.PNG) |

|           Frente de Caixa (`FrmPDV`)            |            Gestão de Produtos (`FrmProdutos`)             |
| :---------------------------------------------: | :-------------------------------------------------------: |
| ![PDV](PapelariaSystem/docs/images/frm_pdv.png) | ![Produtos](PapelariaSystem/docs/images/frm_produtos.png) |
