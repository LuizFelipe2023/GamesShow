
# 🎮 GamesShow

Sistema desenvolvido com ASP.NET Core MVC para gerenciamento de jogos e gêneros, agora com **autenticação e autorização via ASP.NET Core Identity**.

---

# 🚀 Tecnologias

* C#
* ASP.NET Core MVC
* Entity Framework Core
* ASP.NET Core Identity
* SQLite
* Bootstrap 5
* Razor Views

---

# 📂 Estrutura do Projeto

```text
Controllers/
Models/
ViewModels/
Views/
Services/
Data/
Migrations/
wwwroot/
````

---

# 🔐 Autenticação e Autorização

O sistema agora conta com:

## ✔ Autenticação

* Login de usuários
* Registro de conta
* Logout
* Cookies de autenticação (Identity)

## ✔ Autorização

* Proteção de rotas com `[Authorize]`
* Acesso restrito a páginas do sistema
* Controle de acesso baseado em usuário logado

---

# 🧠 Funcionalidades

## 👤 Account

* Registro de usuário
* Login
* Logout

## 🎮 Games

* CRUD de jogos
* Relacionamento many-to-many com gêneros
* Acesso protegido (login obrigatório)

## 🏷️ Genres

* Criar gênero
* Editar gênero
* Listar gêneros
* Excluir gênero
* Acesso protegido (login obrigatório)

---

# ⚙️ Como executar

## Clonar projeto

```bash
git clone <repo-url>
```

Entrar na pasta:

```bash
cd GamesShow
```

---

# 📦 Instalar dependências

```bash
dotnet restore
```

---

# 🗄️ Criar banco

```bash
dotnet ef database update
```

---

# ▶️ Rodar aplicação

```bash
dotnet watch run
```

---

# 🔥 Migrations

Criar migration:

```bash
dotnet ef migrations add NomeMigration
```

Atualizar banco:

```bash
dotnet ef database update
```

Rollback:

```bash
dotnet ef database update NomeMigration
```

Remover migration:

```bash
dotnet ef migrations remove
```

---

# 🎨 Frontend

O projeto utiliza Bootstrap 5 para estilização das Razor Views, com interface moderna inspirada em UI de sistemas SaaS e dashboards.

Layout base em:

```text
Views/Shared/_Layout.cshtml
```

---

# 🏗️ Arquitetura

Fluxo da aplicação:

```text
View
 ↓
Controller
 ↓
Service
 ↓
Entity Framework Core
 ↓
SQLite
```

---

# ✅ Boas práticas utilizadas

* Separação de responsabilidades
* Controllers enxutos
* Services para lógica de negócio
* ViewModels para UI
* Dependency Injection
* Async/Await
* Entity Framework Core
* Migrations
* Autenticação com Identity
* Autorização com [Authorize]

---

# 📚 Aprendizados

Projeto criado para praticar:

* ASP.NET Core MVC
* CRUD completo
* Entity Framework Core
* Relacionamentos many-to-many
* Razor Views
* Bootstrap 5
* Migrations
* Autenticação e autorização (Identity)
* Arquitetura em camadas

---

# 👨‍💻 Autor

Luiz Felipe Frois Neves

