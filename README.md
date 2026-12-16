# Marketplace API

Серверна частина маркетплейсу оголошень на ASP.NET Core 8 з Entity Framework Core та SQLite. Це монолітний застосунок етапу 1 наскрізного проєкту курсу «Розробка клієнт-серверних застосунків».

## Можливості на етапі 1

- Структура проєкту з багатошаровою архітектурою: Controllers → Services → Repositories → Data.
- Доменна модель: User, Category, Listing, Favorite, Message (ER-діаграма в `docs/er-diagram.md`).
- Підключення SQLite через EF Core, сідування початкових даних, автоматичне застосування міграцій при старті.
- Статичний аналіз і форматування: `Directory.Build.props`, `.editorconfig`, аналізатори .NET.
- Службовий endpoint перевірки стану `GET /health`.
- Ендпоїнти для читання: категорії та опубліковані оголошення.

## Вимоги

- .NET SDK 8.0 або новіше
- Git

Перевірка: `dotnet --version`.

## Змінні оточення

| Змінна | Призначення | За замовчуванням |
|---|---|---|
| `ConnectionStrings__Marketplace` | Рядок підключення до бази | `Data Source=marketplace.db` з `appsettings.json` |

Секрети в репозиторії не зберігаються. Для SQLite рядок підключення не містить паролів. Для іншої СУБД передавайте рядок через цю змінну.

## Запуск з нуля

1. Клонувати репозиторій і перейти в його папку:

```bash
git clone <URL-репозиторію> Marketplace
cd Marketplace
```

2. Відновити залежності та зібрати рішення:

```bash
dotnet restore
dotnet build
```

3. Встановити інструмент міграцій один раз:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

4. Створити першу міграцію (потрібна лише при першому запуску або після зміни моделі):

```bash
dotnet ef migrations add InitialCreate --project src/Marketplace.Api --startup-project src/Marketplace.Api
```

5. Запустити застосунок. Міграції застосуються автоматично:

```bash
dotnet run --project src/Marketplace.Api
```

Застосунок стартує за адресою, яку виведе консоль (зазвичай `http://localhost:5xxx`).

## Перевірка

Стан застосунку:

```bash
curl http://localhost:5000/health
```

Очікувана відповідь: `Healthy`. Порт замініть на той, що виведено в консолі.

Категорії:

```bash
curl http://localhost:5000/api/categories
```

Опубліковані оголошення:

```bash
curl http://localhost:5000/api/listings
curl "http://localhost:5000/api/listings?categoryId=1"
curl http://localhost:5000/api/listings/1
```

Оголошення зі статусом Draft (ID 4) та Sold (ID 5) не повертаються публічними ендпоінтами, тому запит `/api/listings/5` повертає 404.

## Статичний аналіз і форматування

Перевірка без змін:

```bash
dotnet format Marketplace.sln --verify-no-changes
```

Автоматичне виправлення:

```bash
dotnet format Marketplace.sln
```

Попередження аналізаторів і правила стилю видно під час `dotnet build`.

## Структура проєкту

```
Marketplace/
├── Directory.Build.props
├── .editorconfig
├── Marketplace.sln
├── docs/
│   └── er-diagram.md
└── src/
    └── Marketplace.Api/
        ├── Contracts/      DTO-записи для відповідей API
        ├── Controllers/    HTTP-ендпоінти
        ├── Services/       бізнес-логіка та маппінг у DTO
        ├── Repositories/   доступ до даних через EF Core
        ├── Data/           AppDbContext, конфігурація моделі, сідування
        ├── Models/         сутності доменної моделі
        ├── Migrations/     міграції EF Core (створюються командою dotnet ef)
        ├── Program.cs
        └── appsettings.json
```

## Історія змін етапу

1. Ініціалізація рішення, статичний аналіз, endpoint `/health`.
2. Доменна модель.
3. Шар даних EF Core, сідування, автоматичні міграції.
4. Репозиторії, сервіси, DTO.
5. Ендпоінти REST.
6. Документація та ER-діаграма.

## Етап 3: файли та тести

- Завантаження зображень до оголошення: `POST /api/listings/{id}/images` (JPEG або PNG, до 5 МБ). Тип файлу визначається за сигнатурою вмісту, а не за розширенням.
- Отримання зображення: `GET /api/listings/images/{fileName}`.
- Каталог зберігання задається в `Storage:UploadPath` (за замовчуванням `uploads/`).
- Нова таблиця `ListingImages` потребує міграції: `dotnet ef migrations add AddListingImages --project src/Marketplace.Api --startup-project src/Marketplace.Api`.
- Тести: `dotnet test tests/Marketplace.Api.Tests`.

## Етап 4: фонові задачі, інтеграції та оптимізація

- Фонова задача `ListingArchiveWorker` (BackgroundService) раз на годину переводить опубліковані оголошення старші за 90 днів у статус `Archived`. Параметри: `Jobs:ArchiveIntervalMinutes` і `Jobs:ArchiveAfterDays`.
- Зовнішня інтеграція: курси валют із публічного API (`ExchangeRates:BaseUrl`). Ендпоїнт `GET /api/listings/{id}/price?currency=USD` повертає ціну оголошення в заданій валюті. Курс кешується в `IMemoryCache` на одну годину, а при недоступності API повертається 503.
- Пагінація списку оголошень: `GET /api/listings?page=1&pageSize=20` (максимум 100). Відповідь містить `items`, `total`, `page`, `pageSize`.
- Вихідне кешування (Output Cache) для списку оголошень на 60 секунд.

## Етап 5: JWT-автентифікація

- Реєстрація: `POST /api/auth/register` (новий користувач отримує роль Buyer).
- Вхід: `POST /api/auth/login` повертає JWT-токен `accessToken`.
- Паролі зберігаються як PBKDF2-SHA256 (100 000 ітерацій) з окремою сіллю.
- Створення оголошення: `POST /api/listings` з заголовком `Authorization: Bearer <token>`, доступно ролям Seller та Admin.
- Завантаження зображень доступне тільки Seller та Admin.
- Параметри токена: `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiresMinutes`. У продакшені ключ передавайте змінною `Jwt__Key`, а не зберігайте в `appsettings.json`.
- Тестові акаунти з сідування: `seller@example.com` і `admin@example.com`, пароль `Password123!`.
- Оновлено модель User (поле PasswordHash) і сідування: потрібна нова міграція, `dotnet ef migrations add AddAuth --project src/Marketplace.Api --startup-project src/Marketplace.Api`.

## Етап 6: авторизація та захист від типових атак

- Політика `ListingOwnerOrAdmin`: змінювати оголошення (`PUT /api/listings/{id}`) може власник або адміністратор. Для інших повертається 403.
- Ролі: створювати оголошення і завантажувати зображення можуть тільки Seller та Admin. Роль при реєстрації завжди Buyer, підвищити роль через API не можна.
- Ліміт запитів: `POST /api/auth/*` дозволяє 10 запитів за хвилину з однієї IP-адреси, далі повертається 429.
- Заголовки безпеки: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Content-Security-Policy`.
- CORS: дозволені джерела задаються в `Cors:AllowedOrigins`, інші домени не отримують доступу.
- Обмеження розміру тіла запиту: 6 МБ.
- Помилки віддаються у форматі ProblemDetails без трасувань стеку.
- Захист від SQL-ін'єкцій: усі запити йдуть через EF Core з параметрами, сирий SQL не використовується.
- Для входу повідомлення про помилку однакове для неіснуючого email і невірного пароля, щоб не розкривати наявність акаунтів.

## Етап 7: зовнішня автентифікація (Google OAuth)

- Вхід: відкрийте у браузері `GET /api/auth/google/login`. Застосунок перенаправить на сторінку входу Google, а після підтвердження поверне JSON з JWT-токеном (той самий формат, що і при звичайному вході).
- Callback: `GET /api/auth/google/callback`. Якщо користувача з таким email немає, створюється акаунт з роллю Buyer. Такі акаунти входять тільки через Google, пароль для них не задано.
- Налаштування клієнта в Google Cloud Console: створіть OAuth Client ID типу Web application і додайте Authorized redirect URI `<адреса застосунку>/signin-google`, наприклад `https://localhost:7000/signin-google`.
- Змінні оточення: `Authentication__Google__ClientId` і `Authentication__Google__ClientSecret`. Без ClientId вхід через Google вимкнено, ендпоїнт повертає 503, а застосунок працює як раніше.
- Тести: `dotnet test tests/Marketplace.Api.Tests`.
