# Papelaria

## Estrutura do projeto

```text
PapelariaSystem/
|-- docs/
|   |-- diagramas/       # Arquivos fonte dos diagramas MER e fluxogramas
|   `-- database/        # 01_create_schema.sql e 02_seed_data.sql
|-- src/
|   `-- PapelariaSystem/
|       |-- Connection/  # Gerenciamento da conexao MySQL
|       |-- Model/       # Entidades do dominio
|       |-- DAO/         # Operacoes de acesso ao banco
|       |-- Forms/
|       |   |-- Cadastros/
|       |   |-- Operacoes/
|       |   `-- Relatorios/
|       `-- Utils/       # Sessao, seguranca e validacao
`-- README.md
```

Os diretorios reservados receberam um arquivo `.gitkeep` enquanto nao possuem arquivos de implementacao.