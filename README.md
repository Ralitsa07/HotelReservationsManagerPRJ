# Hotel Reservations Manager

ASP.NET Core уеб приложение за управление на хотелски резервации. Изградено с Razor Pages, Entity Framework Core и SQL Server.

---

## Изисквания

Преди да стартираш проекта, увери се, че имаш инсталирано:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) или **SQL Server LocalDB** (включен с Visual Studio)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) или [VS Code](https://code.visualstudio.com/) с C# разширение

---

## Настройка на базата данни

Проектът използва SQL Server. Имаш два начина да настроиш базата:

### Вариант 1 — Чрез SQL скрипт (препоръчително)

1. Отвори **SQL Server Management Studio (SSMS)** или **Azure Data Studio**
2. Свържи се към своя SQL Server (или `(localdb)\MSSQLLocalDB` ако ползваш LocalDB)
3. Отвори файла `Hotel_Reservations_Manager.sql` от репото
4. Изпълни скрипта с **F5** — той ще създаде базата и всички таблици автоматично

### Вариант 2 — Чрез Entity Framework Migrations

Отвори терминал в папката на проекта и изпълни:

```bash
dotnet ef database update --context HotelReservationsManagerContext
dotnet ef database update --context AuthDbContext
```

---

## Конфигурация на connection string

Отвори файла `appsettings.json` и провери connection string-а:

```json
"ConnectionStrings": {
  "HotelReservationsManagerContext": "Server=(localdb)\\MSSQLLocalDB;Database=Hotel_Reservations_Manager;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

**Ако ползваш LocalDB** — не се налага промяна.

**Ако ползваш пълен SQL Server** — промени `Server=(localdb)\\MSSQLLocalDB` с адреса на своя сървър, например:

```json
"Server=localhost;Database=Hotel_Reservations_Manager;User Id=sa;Password=ТВОЯТА_ПАРОЛА;TrustServerCertificate=True;"
```

---

## Стартиране на проекта

### С Visual Studio
1. Отвори `HotelReservationsManager.sln`
2. Натисни **F5** или бутона ▶ Run

### С командния ред
```bash
cd HotelReservationsManager
dotnet run
```

След стартиране приложението ще е достъпно на `https://localhost:5001` (или порта показан в конзолата).

---

## Вход в системата

При първо стартиране автоматично се създава администраторски акаунт:

| Поле | Стойност |
|------|----------|
| Email | `admin@hotel.com` |
| Парола | `Admin123!` |

---

## Функционалности

| Функция | Admin | Служител |
|---------|-------|----------|
| Управление на потребители (CRUD) | ✅ | ❌ |
| Управление на стаи (CRUD) | ✅ | само преглед |
| Управление на клиенти (CRUD) | ✅ | ✅ |
| Управление на резервации (CRUD) | ✅ | ✅ |
| Изтриване на клиенти | ✅ | ❌ |

---

## Структура на проекта

```
HotelReservationsManager/
├── Models/                  # Entity класове и DbContext
├── Pages/
│   ├── Account/             # Login, Logout, Register
│   ├── Clients/             # CRUD за клиенти
│   ├── Rooms/               # CRUD за стаи
│   ├── Reservations/        # CRUD за резервации
│   ├── Users/               # CRUD за потребители
│   └── Shared/              # Layout и частични изгледи
├── ViewModels/              # ViewModel класове
├── Migrations/              # EF Core миграции
├── Program.cs               # Конфигурация и middleware
└── appsettings.json         # Настройки на приложението
```

---

## Често срещани проблеми

**Грешка при стартиране — не може да се свърже с базата:**
- Провери дали SQL Server / LocalDB е стартиран
- Провери connection string-а в `appsettings.json`

**LocalDB не е инсталиран:**
- Инсталирай го чрез Visual Studio Installer → Individual Components → „SQL Server Express LocalDB"
- Или изтегли го директно от [Microsoft](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition)

**Портът е зает:**
- Промени порта в `Properties/launchSettings.json`
