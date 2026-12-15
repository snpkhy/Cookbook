# Cookbook

A Windows desktop app for collecting your recipes and turning them into a **printable cookbook**: pick recipes, arrange chapters, choose a cover and layout, and export a ready-to-print PDF with a table of contents and page numbers.

## Features

- **Recipes.** Ingredients with amounts, step-by-step instructions, photos, nutrition info, difficulty, course (breakfast, main dish, dessert…) and categories.
- **Favorites and collections** to group recipes your way.
- **Cookbook builder.** Combine recipes, chapters and free text pages, then choose:
  - a cover layout and a recipe page layout
  - a table of contents
  - page numbers, margins and orientation
- **PDF export and printing.** Cookbooks are rendered with [QuestPDF](https://www.questpdf.com) and saved to `Documents/Cookbooks`, or sent straight to the printer.
- **User accounts.** Registration, login, switching between accounts, and an admin role.
- **Dark and light themes** (MahApps.Metro) and a UI language switch.

## Tech stack

| Area | Technology |
|---|---|
| UI | WPF (.NET 8), [MahApps.Metro](https://mahapps.com) + IconPacks |
| Architecture | MVVM with [Prism](https://prismlibrary.com) (Unity container, regions, event aggregator), services and DAOs |
| Storage | SQLite via Entity Framework Core 9 |
| Documents | [QuestPDF](https://www.questpdf.com) (cookbook PDF), Aspose.Words |
| Localization | XML translation dictionaries loaded through a `LanguageTranslation` library |

## Data model

Recipes, ingredients (many-to-many through `RecipeIngredient`), instruction steps, photos, nutrition info, categories, collections and users are separate EF Core entities in one SQLite database (`DataBase.db`). A cookbook is a list of items (`RecipeCookbookItem`, `ChapterCookbookItem`, `TextPageCookbookItem`) plus its page settings.

## Getting started

Requirements: Windows 10/11 and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
git clone https://github.com/snpkhy/Cookbook.git
cd Cookbook
dotnet run --project Cookbook
```

> The project references a local `LanguageTranslation.dll` (see `Cookbook.csproj`). Put it in `Cookbook/bin/Debug/net8.0-windows/` before building, or replace the reference with your own translation provider.

The SQLite database is created next to the executable on first run.

## Project structure

```
Cookbook/
├── Views/          Home, recipes, categories, courses, favorites, cookbooks, account, settings, help
├── ViewModels/     One view model per view (Prism BindableBase)
├── Services/       RecipeService, CategoryService, UserService, PdfService, NavigationService
├── Dao/            Users, settings and translations access
├── DataBase/       EF Core context (SQLite)
├── Models/         Recipe, Ingredient, InstructionStep, NutritionInfo, cookbook items, enums
├── Converters/     XAML value converters
├── Helpers/        Theme manager, cryptography helpers
└── Resources/      Shared XAML styles, logo and default avatar
```
