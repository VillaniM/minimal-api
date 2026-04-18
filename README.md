# Minimal API - Gerenciamento de Administradores e Veículos

Uma API RESTful robusta desenvolvida com **ASP.NET Core Minimal APIs**, implementando autenticação JWT, camadas de serviços bem definidas e testes unitários automatizados.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Funcionalidades](#funcionalidades)
- [Arquitetura e Estrutura do Projeto](#arquitetura-e-estrutura-do-projeto)
- [Tecnologias e Ferramentas](#tecnologias-e-ferramentas)
- [Requisitos](#requisitos)
- [Instalação e Configuração](#instalação-e-configuração)
- [Como Executar](#como-executar)
- [Documentação da API](#documentação-da-api)
- [Testes](#testes)
- [Estrutura do Banco de Dados](#estrutura-do-banco-de-dados)

---

## 🎯 Visão Geral

Esta é uma **Minimal API** desenvolvida com o framework **ASP.NET Core 8.0**, seguindo os princípios de **Minimal APIs** da Microsoft, que oferece uma forma leve e produtiva de construir APIs HTTP. O projeto implementa um sistema de gerenciamento de **Administradores** e **Veículos** com:

- ✅ Autenticação e autorização via **JWT (JSON Web Tokens)**
- ✅ Persistência de dados com **Entity Framework Core 9.0**
- ✅ Banco de dados **MySQL**
- ✅ Documentação automática via **Swagger UI**
- ✅ Validação de dados em camadas
- ✅ Testes automatizados com **MSTest**
- ✅ Estrutura em camadas bem organizada

---

## ⚡ Funcionalidades

### Autenticação e Administradores
- **Login de Administrador**: Autenticação via email e senha
- **Geração de Token JWT**: Tokens com expiração de 24 horas
- **Criação de Administrador**: Registro de novos administradores com perfil (Admin ou Usuário)
- **Perfis de Acesso**: Sistema de perfis para controle de autorização

### Gerenciamento de Veículos
- **Listar Veículos**: Obter todos os veículos registrados
- **Buscar Veículo por ID**: Consulta específica de veículos
- **Criar Veículo**: Registro de novos veículos com validações
- **Atualizar Veículo**: Modificação de dados de veículos existentes
- **Deletar Veículo**: Remoção de veículos do sistema

### Segurança
- Proteção de endpoints com autenticação JWT
- Validação de entrada em todas as operações
- Tratamento de exceções e erros padronizado

---

## 🏗️ Arquitetura e Estrutura do Projeto

O projeto segue o padrão de **Arquitetura em Camadas** para garantir separação de responsabilidades:

### Estrutura de Diretórios

```
minimal-api/
│
├── API/                                 # Camada de Apresentação (API)
│   ├── Program.cs                      # Ponto de entrada da aplicação
│   ├── Startup.cs                      # Configuração de serviços e middlewares
│   ├── appsettings.json                # Configurações de produção
│   ├── appsettings.Development.json    # Configurações de desenvolvimento
│   ├── minimal-api.csproj              # Arquivo de projeto
│   │
│   ├── Dominio/                        # Camada de Domínio (Lógica de Negócio)
│   │   ├── DTOs/                       # Data Transfer Objects (Contratos de API)
│   │   │   ├── AdministradorDTO.cs     # DTO para criação/atualização de administrador
│   │   │   ├── LoginDTO.cs             # DTO para login
│   │   │   └── VeiculoDTO.cs           # DTO para criação/atualização de veículo
│   │   │
│   │   ├── Entidades/                  # Modelos de Domínio (Entidades do Banco)
│   │   │   ├── Administrador.cs        # Entidade de Administrador
│   │   │   └── Veiculo.cs              # Entidade de Veículo
│   │   │
│   │   ├── Enuns/                      # Enumerações
│   │   │   └── Perfil.cs               # Enum de perfis de acesso (Admin, Usuário)
│   │   │
│   │   ├── Interfaces/                 # Contratos de Serviços
│   │   │   ├── IAdministradorServico.cs    # Interface para serviço de Administrador
│   │   │   └── IVeiculoServico.cs         # Interface para serviço de Veículo
│   │   │
│   │   ├── ModelViews/                 # Modelos de Visualização (Respostas da API)
│   │   │   ├── AdministradorLogado.cs  # Response do login com token
│   │   │   ├── AdministradorModelView.cs   # Response de Administrador
│   │   │   ├── ErrosDeValidacao.cs     # Response de erros
│   │   │   └── Home.cs                 # Response da rota raiz
│   │   │
│   │   └── Servicos/                   # Implementação da Lógica de Negócio
│   │       ├── AdministradorServico.cs # Serviço de Administrador
│   │       └── VeiculoServico.cs       # Serviço de Veículo
│   │
│   ├── Infraestrutura/                 # Camada de Infraestrutura (Persistência)
│   │   └── Db/
│   │       └── DbContexto.cs           # DbContext do Entity Framework
│   │
│   └── Migrations/                     # Migrations do Entity Framework
│       ├── 20260107224751_AdministradorMigration.cs
│       ├── 20260113012629_SeedAdministrador.cs
│       ├── 20260114003357_VeiculosMigration.cs
│       └── DbContextoModelSnapshot.cs
│
├── Teste/                              # Projeto de Testes Automatizados
│   ├── Teste.csproj                    # Arquivo de projeto de testes
│   ├── appsettings.Testing.json        # Configurações para testes
│   │
│   ├── Domain/                         # Testes de domínio
│   │   └── Entidades/
│   │       └── AdministradorTeste.cs   # Testes da entidade Administrador
│   │
│   ├── Requests/                       # Testes de requisições HTTP
│   │   └── AdministradorRequestTeste.cs    # Testes de endpoints
│   │
│   ├── Helpers/                        # Utilitários para testes
│   │   └── Setup.cs                    # Configuração de testes
│   │
│   └── Mocks/                          # Mocks de serviços
│       ├── AdministradorServicoMock.cs
│       └── VeiculoServicoMock.cs
│
├── minimal-api.sln                     # Arquivo de solução Visual Studio
├── dump-minimal-api-202601251346.sql   # Dump do banco de dados
└── README.md                           # Este arquivo
```

### Fluxo de Requisição

```
┌─────────────────────────────────────────────────────────────┐
│ Cliente HTTP (Postman, Frontend, etc.)                      │
└────────────────────┬────────────────────────────────────────┘
                     │ Requisição HTTP
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ Startup.cs - Middleware & Endpoints (API)                  │
│ - Autenticação JWT                                          │
│ - Validação de entrada                                      │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ Serviços (AdministradorServico, VeiculoServico)            │
│ - Implementação da lógica de negócio                        │
│ - Validações específicas do domínio                         │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ DbContexto (Entity Framework Core)                          │
│ - Acesso ao banco de dados                                  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ MySQL Database                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## 🛠️ Tecnologias e Ferramentas

### Backend Framework
- **ASP.NET Core 8.0**: Framework web de alto desempenho da Microsoft
- **Minimal APIs**: Abordagem moderna e simplificada para criar APIs

### Autenticação e Segurança
- **JWT (JSON Web Tokens)**: Autenticação stateless com expiração de 24 horas
- **Microsoft.AspNetCore.Authentication.JwtBearer**: Validação de tokens JWT

### Persistência de Dados
- **Entity Framework Core 9.0**: ORM para .NET
- **Pomelo.EntityFrameworkCore.MySql**: Provider MySQL para EF Core
- **MySQL**: Banco de dados relacional
- **Migrations**: Versionamento de schema do banco

### Documentação de API
- **Swagger UI (Swashbuckle)**: Documentação interativa da API
- **Microsoft.OpenApi**: Suporte a OpenAPI 3.0
- **Autenticação Bearer no Swagger**: Integração de JWT na documentação

### Testes
- **MSTest**: Framework de testes unitários da Microsoft
- **Microsoft.AspNetCore.Mvc.Testing**: Testes de integração

### Configuração
- **appsettings.json**: Gerenciamento de configurações por ambiente
- **IConfiguration**: Leitura de configurações do .NET Core

### Padrões de Projeto
- **Repository Pattern**: Abstração de dados (via Entity Framework)
- **Service Layer**: Separação de lógica de negócio
- **DTO (Data Transfer Object)**: Comunicação entre camadas
- **Dependency Injection**: Inversão de controle nativa do ASP.NET Core

---

## 📋 Requisitos

- **.NET 8.0 SDK** ou superior
- **MySQL 8.0** ou superior
- **Visual Studio 2022** ou **Visual Studio Code**
- **Postman** ou **Insomnia** (para testar a API)

---

## 🚀 Instalação e Configuração

### 1. Clonar o Repositório

```bash
git clone https://github.com/VillaniM/minimal-api.git
cd minimal-api
```

### 2. Configurar Banco de Dados

#### Opção A: Restaurar Dump do Banco

```bash
mysql -u root -p < dump-minimal-api-202601251346.sql
```

#### Opção B: Criar Banco Manualmente

```bash
mysql -u root -p
```

```sql
CREATE DATABASE minimal_api CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE minimal_api;
```

### 3. Configurar Conexão

Edite o arquivo `API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Mysql": "Server=localhost;Database=minimal_api;User=root;Password=sua_senha;"
  },
  "Jwt": "sua_chave_secreta_aqui_com_minimo_32_caracteres"
}
```

### 4. Restaurar Dependências

```bash
dotnet restore
```

### 5. Executar Migrations (se necessário)

```bash
cd API
dotnet ef database update
cd ..
```

---

## ▶️ Como Executar

### Execução via CLI

```bash
cd API
dotnet run
```

A API estará disponível em: `https://localhost:5001` (HTTPS) ou `http://localhost:5000` (HTTP)

### Execução via Visual Studio

1. Abra a solução: `minimal-api.sln`
2. Defina `API` como projeto inicial
3. Pressione `F5` ou clique em "Start Debugging"

### Execução de Testes

```bash
cd Teste
dotnet test
```

---

## 📚 Documentação da API

### Acesso ao Swagger

Após iniciar a API, acesse: **http://localhost:5000/swagger**

### Endpoints Principais

#### 1. **Home**
```
GET /
```
Retorna informações sobre a API.

---

#### 2. **Autenticação de Administrador**
```
POST /administradores/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "senha": "senha123"
}
```

**Response (200 OK):**
```json
{
  "email": "admin@example.com",
  "perfil": "Admin",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

#### 3. **Criar Administrador**
```
POST /administradores
Content-Type: application/json
Authorization: Bearer {token}

{
  "email": "novo@example.com",
  "senha": "senha123",
  "perfil": "Usuario"
}
```

---

#### 4. **Listar Veículos**
```
GET /veiculos
Authorization: Bearer {token}
```

---

#### 5. **Criar Veículo**
```
POST /veiculos
Content-Type: application/json
Authorization: Bearer {token}

{
  "nome": "Uno",
  "marca": "Fiat",
  "ano": 2020
}
```

---

#### 6. **Atualizar Veículo**
```
PUT /veiculos/{id}
Content-Type: application/json
Authorization: Bearer {token}

{
  "nome": "Uno Mille",
  "marca": "Fiat",
  "ano": 2021
}
```

---

#### 7. **Deletar Veículo**
```
DELETE /veiculos/{id}
Authorization: Bearer {token}
```

---

## ✅ Testes

### Estrutura de Testes

O projeto inclui testes automatizados para:
- Validação de entidades
- Testes de requisições HTTP
- Mocks de serviços

### Executar Testes

```bash
cd Teste
dotnet test
```

### Executar com Cobertura

```bash
dotnet test /p:CollectCoverage=true
```

---

## 🗄️ Estrutura do Banco de Dados

### Tabela: Administradores

| Coluna | Tipo | Descrição |
|--------|------|-----------|
| Id | INT (PK) | Identificador único |
| Email | VARCHAR(255) | Email do administrador |
| Senha | VARCHAR(50) | Senha do administrador |
| Perfil | VARCHAR(10) | Perfil de acesso (Admin, Usuario) |

### Tabela: Veículos

| Coluna | Tipo | Descrição |
|--------|------|-----------|
| Id | INT (PK) | Identificador único |
| Nome | VARCHAR(150) | Nome/Modelo do veículo |
| Marca | VARCHAR(100) | Marca/Fabricante |
| Ano | INT | Ano de fabricação |

---

## 📝 Notas Importantes

1. **Segurança**: A chave JWT deve ser uma string segura e única. Nunca commite chaves secretas no repositório.

2. **HTTPS**: Em produção, sempre use HTTPS com certificados válidos.

3. **CORS**: Configure CORS adequadamente se o frontend estiver em outro domínio.

4. **Rate Limiting**: Considere implementar rate limiting para proteger a API.

5. **Logging**: Adicione logging estruturado para melhor observabilidade.

---

## 👨‍💻 Desenvolvedor

**Marcela Villani**

