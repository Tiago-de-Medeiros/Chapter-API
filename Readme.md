\# API Chapter - Gerenciamento de Livros



API desenvolvida em ASP.NET Core (.NET 9) com Entity Framework Core e banco de dados MySQL para o gerenciamento de livros, contendo autenticação via JWT, controle de acesso e documentação via OpenAPI/Swagger.



\## Tecnologias Utilizadas

\- C# / .NET 9

\- ASP.NET Core Web API

\- Entity Framework Core + MySQL

\- Autenticação JWT (Bearer Token)

\- Swagger / OpenAPI



\## Como Executar o Projeto

1\. Execute o script `Chapter.sql` no MySQL para criar o banco de dados `chapter`, as tabelas `Livros` e `Usuarios` e os registros iniciais.

2\. Ajuste a string de conexão `Chapter` no arquivo `appsettings.json`, se necessário.

3\. No terminal, execute:

&#x20;  ```bash

&#x20;  dotnet run

&#x20;  ```

4\. Acesse a documentação interativa em `http://localhost:5154/swagger/index.html`.



\---



\## Evidências de Testes (Swagger)



\### 1. Documentação dos Endpoints no Swagger

!\[Endpoints Swagger](Testes\_Swagger/01-swagger-endpoints.png)



\### 2. Autenticação e Geração de Token JWT (`POST /api/Login`)

!\[Login JWT](Testes\_Swagger/02-login-jwt.png)



\### 3. Proteção de Rota sem Autenticação (`401 Unauthorized`)

!\[Bloqueio 401](Testes\_Swagger/03-erro-401-sem-token.png)



\### 4. Consulta de Livros com Sucesso (`200 OK`)

!\[CRUD Sucesso](Testes\_Swagger/04-crud-sucesso.png)



