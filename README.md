# Список покупок (ShoppingListApp)

Небольшое Windows Forms-приложение для ведения списка покупок: товары отображаются карточками, их можно добавлять, редактировать, удалять и отмечать как купленные.

## Возможности

- Просмотр списка товаров в виде карточек.
- Добавление товара через отдельную форму.
- Редактирование товара через отдельную форму.
- Удаление товара с подтверждением.
- Отметка товара как купленного («в корзине») с сохранением статуса.

## Стек

- C#
- Windows Forms
- .NET 10 (`net10.0-windows`)
- SQLite
- Entity Framework Core 10 (Code First)
- Миграции EF Core
- LINQ

## Реализация

- Модель `Product`: `Id`, `ProductName`, `Quantity`, `Category`, `IsBought`.
- Контекст `AppDbContext : DbContext` с подключением к SQLite (`shopping.db`).
- Главная форма (`Form1`) отображает карточки в `FlowLayoutPanel`.
- Пользовательский компонент `ProductCard : UserControl` для отображения товара.
- Взаимодействие карточки с главной формой реализовано через события C# (`OnEditRequested`, `OnDeleteRequested`, `OnStatusChanged`).
- `DataGridView` и прямые SQL-запросы не используются.

## Требования

- Windows
- .NET SDK 10.0+

## Запуск

Из папки проекта выполните:

```powershell
dotnet run --project .\ShoppingListApp.csproj
```

При запуске приложение применяет миграции EF Core автоматически (`Database.Migrate()`), поэтому отдельная команда обновления БД обычно не требуется.

## Сборка

```powershell
dotnet build .\ShoppingListApp.csproj
```
