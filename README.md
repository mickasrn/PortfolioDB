# Micka Andrea A. Soriano — Portfolio (ASP.NET Core MVC + MySQL)

Full-stack activity (Lesson 5): the same portfolio site from the front-end
activity, now backed by a real MySQL database via EF Core / Pomelo.

**What's database-backed now:**
- **Projects** (the "Leadership & Activities" entries) — full CRUD:
  Create, Read, Update, Delete, with their own controller and views.
- **Skills** — read from the database on the Work page.
- **Contact messages** — the Contact form now actually saves to MySQL
  instead of just being markup. Submissions are viewable at `/Messages`
  (linked as "Inbox" in the footer).

**Theme:** unchanged — black + pink (pink dominant), with the UI/UX
"artboard" motif as the visual signature.

## 1. Set up MySQL

Create an empty database (any local MySQL server — XAMPP, MySQL Workbench,
etc. all work):

```sql
CREATE DATABASE sorianoportfolio;
```

Then open `appsettings.json` and adjust the connection string to match your
own MySQL username/password if they're not the XAMPP defaults:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=sorianoportfolio;User=root;Password=;TreatTinyAsBoolean=true;"
```

You don't need to create any tables by hand — the app creates them
automatically on first run (`Database.EnsureCreated()`) and seeds the two
CV activities + skills list the first time it starts.

## 2. Run it locally

```bash
dotnet restore
dotnet run
```

Open the URL shown in the terminal (e.g. `http://localhost:5080`).

Requires the .NET 8 SDK: https://dotnet.microsoft.com/download

## 3. Try the full-stack parts

- Go to **Work** → **Add New Project** to insert a row into MySQL.
- Use **Edit** / **Delete** on any project card to update/remove it.
- Submit the **Contact** form, then check the **Inbox** link in the footer
  to see it read back from the database.

## Project structure

```
Controllers/
  HomeController.cs      -> Home, About, Contact (GET shows form, POST saves to DB)
  ProjectsController.cs  -> full CRUD: Index, Details, Create, Edit, Delete
  MessagesController.cs  -> read-only inbox of contact submissions
Data/
  ApplicationDbContext.cs -> EF Core DbContext (Projects, Skills, ContactMessages)
  DbInitializer.cs         -> seeds starting data on first run
Models/
  Project.cs, Skill.cs, ContactMessage.cs, ProjectsPageViewModel.cs
Views/
  Home/        -> Index, About, Contact, Error
  Projects/    -> Index, Details, Create, Edit, Delete
  Messages/    -> Index
  Shared/_Layout.cshtml
wwwroot/css/site.css   -> design system (colors, type, layout, forms, tables)
```

## Uploading to GitHub

```bash
git init
git add .
git commit -m "Full-stack portfolio - ASP.NET Core MVC + EF Core + MySQL"
git branch -M main
git remote add origin <your-empty-repo-url>
git push -u origin main
```

Then submit the repository URL as instructed.

> Note: `appsettings.json` contains a local connection string with no
> password (XAMPP default). If your repo is public and your real MySQL
> setup uses a password, swap it for a placeholder before pushing, or move
> it to user secrets / environment variables.
