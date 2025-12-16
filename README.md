# 📊 PesquisaApp API

API RESTful para criação e gerenciamento de **pesquisas**, desenvolvida com **ASP.NET Core** seguindo princípios de **DDD (Domain-Driven Design)**, utilizando **Value Objects** e **Repository Pattern**.

---

## ✨ Visão Geral

O objetivo da aplicação é permitir:

- Criar pesquisas públicas
- Adicionar questões com múltiplas opções
- Coletar respostas de usuários 
- Garantir integridade e consistência das regras de negócio

Toda a lógica de negócio está centralizada no **Domínio**, mantendo a API fina, desacoplada e consistente.

---

## 🛠️ Tecnologias Utilizadas

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Domain-Driven Design (DDD)
- Swagger / OpenAPI
- Postman

---

## 📁 Estrutura do Projeto

```
src/
├── Dcocumentos
├── PesquisaApp.Api
├── PesquisaApp.Domain
├── PesquisaApp.Infrastructure
└── PesquisaApp.Application
```

---

## ▶️ Executando o Projeto Localmente

### 1. Clonar o repositório
```bash
https://github.com/RodrigoAntunesEDM/PesquisaApp.git
cd pesquisaApp
```

### 2. Configurar banco de dados
Ajuste a connection string para o seu SQL Server em `appsettings.json`.

### 3. Criar banco e aplicar migrations
```bash
dotnet ef database update
```

### 4. Executar aplicação
```bash
dotnet run
```

Swagger disponível em:
```
https://localhost:7079/swagger
```

---

## 🧠 Entidades e Value Objects

### Pesquisa (Aggregate Root)
- Gerencia ciclo de vida da pesquisa
- Controla questões e respostas

### Questao (Value Object)
- Texto
- Opções

### Opcao (Value Object)
- Texto

### Resposta (Value Object)
- ChaveRespondente
- Canal
- RespostasQuestoes

### RespostaQuestao (Value Object)
- QuestaoTexto
- OpcaoTexto

---

## 🔌 Endpoints Principais

### Pesquisas
- POST /api/pesquisas
- GET /api/pesquisas
- GET /api/pesquisas/{id}
- PUT /api/pesquisas/{id}/titulo
- POST /api/pesquisas/{id}/inativar
- POST /api/pesquisas/{id}/reativar
- DELETE /api/pesquisas/{id}

### Questões
- POST /api/pesquisas/{id}/questoes
- GET /api/pesquisas/{id}/questoes
- DELETE /api/pesquisas/{id}/questoes

### Respostas
- POST /api/pesquisas/{id}/responder
- GET /api/pesquisas/{id}/respostas
- DELETE /api/pesquisas/{id}/respostas/questoes



---
Coleção Postman e diagrama UML disponível em:

[Documentos](https://github.com/RodrigoAntunesEDM/PesquisaApp/tree/master/Documentos)

---
## 📄 Autor
Rodrigo Antunes
