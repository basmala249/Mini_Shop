# MiniShop

A mini online shop built with ASP.NET Core MVC using in-memory data.

## Features

- Product list displaying all available items from an in-memory collection
- Search products by product name
- Filter products by clicking on a category
- Product details page

## Tech Stack

- ASP.NET Core MVC (.NET 10)
- C# & Razor Views (`.cshtml`)
- In-memory data (no external database required)

## Requirements

- [.NET 10 SDK](https://microsoft.com)
- Git

## Run Locally

1. Clone the repository:
   ```bash
   git clone https://github.com/basmala249/Mini_Shop.git
   ```
2. Navigate to the project folder:
   ```bash
   cd Mini-Shop
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
   *(Or use `dotnet watch` to auto-reload on file changes.)*
4. Open your browser and go to the local URL shown in the terminal (for example, `http://localhost:5089`).

## Project Structure

```text
MiniShop/
├── Controllers/   # Handles requests (HomeController, ProductsController)
├── Models/        # Data models (Product, ErrorViewModel)
├── Views/         # Razor (.cshtml) pages
├── wwwroot/       # Static files (CSS, JS, Bootstrap)
└── Program.cs     # App startup and routing