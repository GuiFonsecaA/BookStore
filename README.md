# 📚 Catálogo de Livros

## Descrição

Este repositório contém uma solução **.NET 10** que implementa um catálogo de livros composto por uma API e uma aplicação cliente MVC/Razor.

### Projetos da Solução

* **CatalogoDeLivros.API** — Web API desenvolvida com ASP.NET Core, Entity Framework Core, Redis Cache e integração com Azure Blob Storage.
* **CatalogoDeLivros.App** — Aplicação MVC (Razor) responsável por consumir a API.
* **CatalogoDeLivros.Domain** — Camada de domínio contendo entidades e contratos.
* **CatalogoDeLivros.Application** — Camada de aplicação contendo serviços e DTOs.
* **CatalogoDeLivros.Infrastructure** — Camada de infraestrutura com persistência e integrações externas.
* **CatalogoDeLivros.Tests** — Projeto de testes unitários utilizando xUnit.

---

## Pré-requisitos

Antes de executar a aplicação, certifique-se de possuir:

* .NET 10 SDK
* Docker e Docker Compose
* Conta no Azure Storage (para upload das capas dos livros)

> **Importante:** Configure sua chave de acesso do Azure Storage nos arquivos `appsettings` e no `docker-compose.yml`.

---

## Como Executar a Aplicação

### Visual Studio

1. Abra a solução `CatalogoDeLivros.slnx`.
2. Defina os projetos de inicialização desejados (`API` e/ou `App`).
3. Configure o arquivo `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "...",
    "AzureBlob": "..."
  }
}
```

4. Execute a aplicação utilizando:

   * `F5` (Debug)
   * `Ctrl + F5` (Sem Debug)

---

### Visual Studio Code / CLI

Abra a pasta raiz da solução e execute os comandos abaixo.

#### Restaurar ferramentas e aplicar migrations

```bash
dotnet tool restore

dotnet ef database update \
  -p CatalogoDeLivros.Infrastructure \
  -s CatalogoDeLivros.API
```

#### Executar a API

```bash
dotnet run --project CatalogoDeLivros.API
```

#### Executar a Aplicação MVC

```bash
dotnet run --project CatalogoDeLivros.App
```

---

### Docker Compose

1. Certifique-se de que o Docker esteja em execução.
2. Na raiz da solução execute:

```bash
docker compose up --build
```

#### Endpoints padrão

| Serviço       | URL                   |
| ------------- | --------------------- |
| API           | http://localhost:5150 |
| Aplicação MVC | http://localhost:5000 |

---

## Funcionalidades

### 📖 Gerenciamento de Livros

* Cadastro de livros contendo:

  * Título
  * Autor
  * Disciplina
  * Série/Ano
  * Descrição
  * Data de publicação
  * Status
  * Capa

### ✏️ Controle de Versão

* Edição e atualização de livros.
* Histórico completo das alterações realizadas.
* Persistência das versões anteriores.

### ☁️ Upload de Capas

* Armazenamento utilizando Azure Blob Storage.
* Implementação In-Memory disponível para desenvolvimento local.

### 🕒 Histórico de Alterações

* Visualização do histórico completo de versões.
* Exibição de todos os campos salvos em cada atualização.

---

## Como Utilizar

### Lista de Livros

Na página inicial é possível:

* Pesquisar livros por texto.
* Navegar entre páginas.
* Visualizar detalhes de um livro.

### Detalhes do Livro

Na tela de detalhes existe o botão **"Exibir Histórico"**, que permite consultar todas as versões registradas do livro.

### Edição de Livro

Na tela de edição é possível:

* Alterar informações do livro.
* Atualizar a capa.
* Salvar uma nova versão do registro.

---

## Executando Migrations Manualmente

Caso seja necessário atualizar o banco manualmente:

```bash
dotnet ef database update \
  -p CatalogoDeLivros.Infrastructure \
  -s CatalogoDeLivros.API
```

### Parâmetros

| Parâmetro | Descrição                             |
| --------- | ------------------------------------- |
| `-p`      | Projeto que contém o `DbContext`      |
| `-s`      | Projeto de inicialização da aplicação |

---

## Arquitetura e Tecnologias

### Plataforma

* .NET 10
* C#

### Arquitetura

Arquitetura em camadas:

```text
Domain
│
├── Application
│
├── Infrastructure
│
└── API / MVC
```

### Camadas

#### Domain

* Entidades
* Interfaces
* Regras de negócio

#### Application

* Serviços de aplicação
* DTOs
* Casos de uso

#### Infrastructure

* Entity Framework Core
* DbContext
* Repositórios
* Integração com Redis
* Integração com Azure Blob Storage

#### API

* ASP.NET Core Web API

#### Cliente

* ASP.NET Core MVC
* Razor Pages
* HttpClient para consumo da API

#### Testes

* xUnit
* Moq

#### Observabilidade

* Serilog
* Logs em console
* Logs em arquivos

---

## Infraestrutura

### Banco de Dados

* SQL Server
* Suporte para execução em containers Docker

### Cache

* Redis (opcional)

### Armazenamento de Arquivos

* Azure Blob Storage
* Implementação In-Memory para ambiente de desenvolvimento

---

## Estrutura de Pastas

```text
CatalogoDeLivros.API/
│
├── API ASP.NET Core

CatalogoDeLivros.App/
│
├── Aplicação MVC / Razor

CatalogoDeLivros.Application/
│
├── Serviços de aplicação
└── DTOs

CatalogoDeLivros.Domain/
│
├── Entidades
└── Interfaces

CatalogoDeLivros.Infrastructure/
│
├── DbContext
├── Repositórios
├── Integrações Blob Storage
└── Integrações Redis

CatalogoDeLivros.Tests/
│
└── Testes unitários

docker-compose.yml
│
└── SQL Server, Redis, API e Aplicação MVC
```

---

## Boas Práticas

* Nunca armazene segredos reais em arquivos de configuração versionados.
* Utilize serviços de gerenciamento de segredos em ambientes produtivos.
* Configure certificados válidos para conexões TLS/SSL.
* Evite utilizar `TrustServerCertificate=True` em produção.
* Automatize migrations e validações por meio de pipelines CI/CD.
* Realize testes de integração antes da publicação.

---

## Contato

Caso deseje sugerir melhorias, reportar problemas ou contribuir com a documentação, abra uma issue ou envie uma solicitação de alteração no repositório.
