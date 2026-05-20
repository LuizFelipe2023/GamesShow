# 🎮 GamesShow

Sistema simples desenvolvido com ASP.NET Core MVC utilizando:

* ASP.NET Core MVC
* Entity Framework Core
* SQLite
* Razor Views
* Bootstrap
* Arquitetura em camadas (Controller + Service + Data)

---

# 🚀 Tecnologias

* C#
* ASP.NET Core MVC
* Entity Framework Core
* SQLite
* Bootstrap 5
* Razor

---

# 📂 Estrutura do Projeto

```text id="read1"
Controllers/
Models/
Views/
Services/
Data/
Migrations/
wwwroot/
```

---

# 🧠 Funcionalidades

## Genres

* Criar gênero
* Editar gênero
* Listar gêneros
* Excluir gênero

## Games

* CRUD de jogos
* Relacionamento many-to-many com gêneros

---

# ⚙️ Como executar

## Clonar projeto

```bash id="read2"
git clone <repo-url>
```

Entrar na pasta:

```bash id="read3"
cd GamesShow
```

---

# 📦 Instalar dependências

```bash id="read4"
dotnet restore
```

---

# 🗄️ Criar banco

```bash id="read5"
dotnet ef database update
```

---

# ▶️ Rodar aplicação

```bash id="read6"
dotnet watch run
```

---

# 🔥 Migrations

Criar migration:

```bash id="read7"
dotnet ef migrations add NomeMigration
```

Atualizar banco:

```bash id="read8"
dotnet ef database update
```

Rollback:

```bash id="read9"
dotnet ef database update NomeMigration
```

Remover migration:

```bash id="read10"
dotnet ef migrations remove
```

---

# 🎨 Bootstrap

O projeto utiliza Bootstrap para estilização das views Razor.

Importado em:

```text id="read11"
Views/Shared/_Layout.cshtml
```

---

# 🏗️ Arquitetura

Fluxo da aplicação:

```text id="read12"
View
 ↓
Controller
 ↓
Service
 ↓
Entity Framework
 ↓
SQLite
```

---

# ✅ Boas práticas utilizadas

* Separação de responsabilidades
* Controllers enxutos
* Services para lógica de negócio
* Models com validação
* Async/Await
* Entity Framework Core
* Dependency Injection

---

# 📚 Aprendizados

Projeto criado para praticar:

* ASP.NET Core MVC
* CRUD completo
* Entity Framework
* Relacionamentos
* Razor Views
* Bootstrap
* Migrations
* Arquitetura web em .NET

---

# 👨‍💻 Autor

Luiz Felipe Frois Neves
