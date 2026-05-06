# 🚀 OrderFlow API

Este é um sistema de gerenciamento de pedidos desenvolvido em **C#** com **ASP.NET Core**. O projeto segue padrões profissionais de arquitetura, focado em escalabilidade e organização.

## 🛠️ Tecnologias Utilizadas

*   **Linguagem:** C#
*   **Framework:** .NET 8.0/10.0
*   **ORM:** Entity Framework Core (Code First)
*   **Banco de Dados:** SQL Server
*   **Documentação:** Swagger (OpenAPI)

## 📁 Estrutura do Projeto

O projeto foi organizado seguindo boas práticas de separação de responsabilidades:
- `Controllers`: Gerenciamento das rotas da API.
- `Models`: Definição das entidades de negócio.
- `Data`: Configuração do contexto do banco de dados (DbContext).
- `Migrations`: Histórico de versões do banco de dados.

## 🚀 Como executar o projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com
   ```

2. Entre na pasta do projeto:
   ```bash
   cd OrderFlow.API
   ```

3. Restaure as dependências e compile:
   ```bash
   dotnet build
   ```

4. Atualize o banco de dados:
   ```bash
   dotnet ef database update
   ```

5. Rode a aplicação:
   ```bash
   dotnet run
   ```

Acesse a documentação interativa em: `http://localhost:5000/swagger`

---
Desenvolvido com foco em aprender a base sólida do ecossistema .NET. 🚀
