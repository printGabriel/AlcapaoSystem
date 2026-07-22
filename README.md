# AlcapaoSystem API

Sistema de gerenciamento para uma loja de jogos de tabuleiro, desenvolvido em **ASP.NET Core (.NET 10)** UTILIZANDO **Clean Architecture**, **Entity Framework Core** e **JWT Authentication**.

O objetivo do projeto é oferecer uma API REST completa para gerenciamento de clientes, funcionários, jogos, reservas, locações, estoque, sessões de jogo e pagamentos.

---

## Tecnologias

- ASP.NET Core (.NET 10);
- C#;
- Entity Framework Core;
- SQL Server;
- JWT Authentication;
- Swagger / OpenAPI;
- Dependency Injection;
- Clean Architecture;
- REST API.

---

## Conceitos aplicados

- Clean Architecture
- SOLID
- Repository Pattern
- Dependency Injection
- JWT Authentication
- Password Hashing
- Exception Middleware
- Entity Framework Core
- Soft Delete
- Code First

---

### Arquitetura

O projeto foi desenvolvido seguindo os princípios da Clean Architecture.

AlcapaoSystem
|
|-- Api
|-- Application
|-- Domain
|-- Infrastructure
|-- Test (em breve)

---

#### Domain

Contém as entidades, regras de negócio e contratos fundamentais da aplicação.

#### Application

Contém os DTO's, interfaces de serviços, interfaces de repositórios e casos de uso.

#### Infrastructure

responsável pelo acesso a dados, Entity Framework Core, autenticação JWT, implementações de serviços e repositórios.

#### Api

Camada responsável pelos endpoints, configurações da aplicação, swagger e middlewares.

---

##### Autenticação

O sistema utiliza autenticação baseada em JWT (JSON Web Token)

 Funcionalidades implementadas:

	- Login;
	- Hash de senha;
	- Geração de Token;
	- Claims;
	- Roles;
	- Seed inicial automático do administrador;
	- Middleware global para tratamento de exceções.

---

###### Funcionalidades implementadas

- Estrutura inicial do projeto;
- Clean Architecture;
- Entity Framework Core;
- SQL Server;
- JWT Authentication;
- Swagger Authentication.


####### Roadmap

	Próximas funcionalidades:
	
	- CRUD de Jogos;
	- CRUD de Clientes;
	- CRUD de Funcionários;
	- Reserva de Jogos;
	- Locação de Jogos;
	- Sessões da Loja;
	- Controle de Estoque;
	- Pedidos de Alimentação;
	- Pagamentos;
	- Notificações.


######## Como executar

1. Clone o repositório

	bash:
	git clone <url-do-projeto>

2. Configure a Connection String no appsettings.json;

3. Configure uma SecretKey prórpia no arquivo appsettings.json ou através de variáveis de ambiente;

3. Execute as migrations;

4. Execute a aplicação;

5. Acesso o Swagger.


######## Objetivo

Este projeto está sendo desenvolvido com foco em aprendizado e aplicação de boas práticas de arquitetura de software, simulando um ambiente profissional de desenvolvimento.