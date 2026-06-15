CatalogoDeLivros
Descrição
Este repositório contém uma solução .NET 10 que implementa um catálogo de livros composto por uma API e uma aplicação cliente (MVC/Razor). Principais projetos:
•	CatalogoDeLivros.API — Web API (ASP.NET Core, EF Core, Redis cache, integração com Azure Blob)
•	CatalogoDeLivros.App — Aplicação MVC (Razor) que consome a API
•	CatalogoDeLivros.Domain / CatalogoDeLivros.Application / CatalogoDeLivros.Infrastructure — camadas de domínio, aplicação e infraestrutura
•	CatalogoDeLivros.Tests — testes unitários (xUnit)
Pré-requisitos
•	.NET 10 SDK
•	Docker \& Docker Compose (para executar SQL Server + Redis + containers)
•	Conta Azure Storage para upload de capas. Alterar nas configurações da aplicação (appsettings) e no Docker compose a sua chave publica do Azure Storage
Como rodar a aplicação

1. Pelo Visual Studio
•	Abra a solução CatalogoDeLivros.slnx no Visual Studio
•	Defina o(s) projeto(s) de inicialização (API e/ou App)
•	Configure appsettings.Development.json (ConnectionStrings:DefaultConnection e, opcionalmente, ConnectionStrings:AzureBlob)
•	Execute (F5 ou Ctrl+F5)
2. Pelo Visual Studio Code / CLI
•	Abra a pasta da solução
•	(Opcional) Restaure ferramentas e aplique migrations:
•	dotnet tool restore
•	dotnet ef database update -p CatalogoDeLivros.Infrastructure -s CatalogoDeLivros.API
•	Execute os projetos:
•	dotnet run --project CatalogoDeLivros.API
•	dotnet run --project CatalogoDeLivros.App
3. Pelo Docker Compose
•	Certifique-se que o Docker está rodando
•	No diretório raiz da solução execute:
•	docker compose up --build
•	Endpoints padrão:
•	API: http://localhost:5150
•	App (cliente): http://localhost:5000
Funcionalidades do sistema
•	Cadastro de livros: título, autor, disciplina, série/ano, descrição, data de publicação, status e capa.
•	Edição/atualização de livros com persistência de versão (histórico).
•	Upload de capa (armazenamento em Blob ou implementação in-memory para dev).
•	Visualização do histórico de versões por livro (grid com todos os campos salvos em cada versão).
Como utilizar
•	Na página inicial (lista de livros) você pode filtrar por texto, navegar por páginas e abrir detalhes de cada livro.
•	Na tela de Detalhes há um botão "Exibir Histórico" para ver o histórico completo do livro.
•	Na tela de Edição é possível alterar campos e enviar nova capa.
Rodando migrações manualmente
•	Pelo CLI, a partir da raiz da solução: dotnet ef database update -p CatalogoDeLivros.Infrastructure -s CatalogoDeLivros.API (-p aponta para o projeto que contém o DbContext; -s aponta para o projeto de inicialização)
Arquitetura e tecnologias
•	Plataforma: .NET 10 (C#)
•	Arquitetura: camadas (Domain / Application / Infrastructure)
•	Domain: entidades e interfaces
•	Application: serviços e DTOs
•	Infrastructure: EF Core DbContext, repositories, integrações (Blob, Redis)
•	API: ASP.NET Core Web API (CatalogoDeLivros.API)
•	EF Core (Microsoft.EntityFrameworkCore) para acesso a dados
•	SQL Server (pode rodar em container via Docker Compose)
•	Redis (cache distribuído, opcional)
•	Integração com Azure Blob Storage para armazenar capas (implementações real e in-memory para desenvolvimento)
•	Client: ASP.NET Core MVC / Razor (CatalogoDeLivros.App)
•	Consome a API via HttpClient (configurado com ApiBaseUrl)
•	Views Razor com componentes parciais para formulários e validação
•	Testes: xUnit e Moq para testes unitários da camada de aplicação e repositórios
•	Observabilidade: Serilog para logs em console e arquivos
Estrutura de pastas
•	CatalogoDeLivros.API/  -> API
•	CatalogoDeLivros.App/  -> Aplicação cliente (MVC/Razor)
•	CatalogoDeLivros.Application/ -> Serviços da aplicação, DTOs
•	CatalogoDeLivros.Infrastructure/ -> EF DbContext, repositories, blob/redis implementations
•	CatalogoDeLivros.Domain/ -> Entidades e interfaces
•	docker-compose.yml -> arquivo para subir dependências e containers localmente (SQL Server, Redis, API, App)
Boas práticas
•	Não coloque segredos reais no docker-compose para produção; use secret managers.
•	Para produção, use certificados válidos para SQL Server/TLS e não use TrustServerCertificate=True.
•	Automatize migrations em CI/CD e execute validações de integração.
Contato
Se precisar de ajustes na documentação ou nos scripts, descreva o que deseja alterar.

