# WeldingService

REST API мастерской по изготовлению металлоконструкций. Через API можно зарегистрировать заказчика, оформить заказ, согласовать цену и сроки, поставить работу в очередь и отслеживать её выполнение.

[Скриншоты Postman](docs/postman/) · [Модель данных](docs/data-model.md) · [ER-диаграмма PostgreSQL](docs/WeldingService.pgerd.png)

## Лабораторные работы по КПиР

| Работа | Реализация | Материалы |
|---|---|---|
| №4. Слой доступа к данным | Модели, репозитории, миграции EF Core, интеграционный тест CRUD | [Код](https://github.com/Kaifarik-Nik/WeldingService/pull/1) · [Документация и схема](https://github.com/Kaifarik-Nik/WeldingService/pull/2) |
| №5. REST API и бизнес-логика | Контроллеры, схемы запросов и ответов, сервисы, проверка переходов между статусами | [Запросы и ответы в Postman](docs/postman/) |

## Запуск

Понадобятся .NET SDK 9, PostgreSQL и доступ к NuGet для восстановления пакетов. В проекте используются C#, ASP.NET Core Web API, Entity Framework Core 9, провайдер Npgsql и xUnit.

### 1. Подготовить проект

Выполните команды PowerShell из корня репозитория, где находятся папки «WeldingService» и «WeldingService.Tests».

```powershell
dotnet restore .\WeldingService\WeldingService.sln
dotnet build .\WeldingService\WeldingService.sln --no-restore
```

### 2. Настроить PostgreSQL

Создайте учебную базу, например `welding_lab`. В папке `WeldingService` создайте локальный файл `appsettings.Development.json` или добавьте в существующий файл раздел `ConnectionStrings`. Замените параметры подключения своими.

```json
{
  "ConnectionStrings": {
    "Welding": "Host=localhost;Port=5432;Database=welding_lab;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Файл исключён из Git. В опубликованном `appsettings.json` значение `Welding` оставлено пустым. Также можно задать строку подключения через переменную окружения `ConnectionStrings__Welding`.

### 3. Применить миграции и запустить API

Если инструмент `dotnet-ef` ещё не установлен, выполните один раз:

```powershell
dotnet tool install --global dotnet-ef --version "9.*"
```

В репозитории уже есть миграция `InitialCreate`. Примените её и запустите приложение в том же окне PowerShell.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project .\WeldingService --startup-project .\WeldingService
dotnet run --project .\WeldingService --no-launch-profile --urls http://localhost:5080
```

Откройте [список заказов](http://localhost:5080/api/orders). Если база пуста, ожидается ответ `200 OK` с телом `[]`. При запуске из Visual Studio используйте адрес из строки `Now listening on`.

## Маршруты API

| Метод | Путь | Действие | Успех |
|---|---|---|---|
| POST | `/api/customers` | Зарегистрировать заказчика | 201 |
| POST | `/api/orders` | Создать заказ | 201 |
| GET | `/api/orders` | Получить все заказы | 200 |
| GET | `/api/orders/{id}` | Получить заказ по номеру | 200 |
| GET | `/api/orders/queue` | Показать очередь активных заказов | 200 |
| PUT | `/api/orders/{id}` | Заменить карточку заказа | 200 |
| PATCH | `/api/orders/{id}` | Изменить только статус | 200 |
| DELETE | `/api/orders/{id}` | Удалить заказ | 204 |

## Пример проверки в Postman

Используйте базовый адрес `http://localhost:5080`. Для запросов с телом выберите **Body → raw → JSON**. В примере заказчик получил номер 7, а заказ — 12. Подставляйте значения из своих ответов.

**1. Зарегистрировать заказчика** — `POST /api/customers`

```json
{
  "name": "Иван Тестов",
  "email": "test@example.org"
}
```

**2. Создать заказ** — `POST /api/orders`. В поле `customerId` передайте номер заказчика из первого ответа.

```json
{
  "customerId": 7,
  "description": "Кованые ворота шириной 3 м"
}
```

**3. Запланировать изготовление** — `PUT /api/orders/12`. В URL укажите номер заказа из второго ответа. PUT принимает полную карточку, поэтому повторите все значения, которые нужно сохранить.

```json
{
  "customerId": 7,
  "description": "Кованые ворота шириной 3 м",
  "plannedStart": "2027-03-10",
  "dueDate": "2027-03-20",
  "agreedPrice": 45000,
  "status": "Scheduled"
}
```

**4. Начать изготовление** — `PATCH /api/orders/12`

```json
{
  "status": "Manufacturing"
}
```

**5. Завершить заказ** — повторите PATCH с телом `{"status":"Completed"}`. Заказ исчезнет из очереди, но останется в общем списке. Повторная попытка перевести его в `Manufacturing` вернёт `400 Bad Request`.

## Бизнес-правила

- У заказчика должен быть хотя бы один способ связи — телефон, электронная почта или профиль VK.
- Для заказа нужен существующий заказчик. Ссылка на работу из портфолио необязательна.
- Цена может быть не задана. Указанная цена должна быть неотрицательной и содержать не более двух знаков после запятой.
- Для планирования обязательна дата начала. Срок выполнения не может быть раньше неё.
- Очередь показывает сначала запланированные работы по дате начала, затем обращения без даты. Завершённые и отменённые заказы в неё не входят.

Кратчайший путь до завершения — `New → Scheduled → Manufacturing → Completed`. Перейти сразу из `New` или `Scheduled` в `Completed` нельзя.

| Текущий статус | Допустимые следующие этапы |
|---|---|
| New | Consultation, Measurement, Sketch, Scheduled |
| Consultation | Measurement, Sketch, Scheduled |
| Measurement | Sketch, Scheduled |
| Sketch | Scheduled |
| Scheduled | Manufacturing |
| Manufacturing | Painting, Installation, Completed |
| Painting | Installation, Completed |
| Installation | Completed |
| Completed, Cancelled | Смена статуса запрещена |

Любой незакрытый заказ можно отменить, указав `Cancelled`. Статусы передаются строками. Правила действуют для PUT и PATCH.

### Ошибки

| Код | Причина |
|---|---|
| 400 | Неверные входные данные или нарушение бизнес-правила |
| 404 | Заказ с указанным номером не найден |
| 409 | Конфликт записи или нарушение ограничения целостности БД |
| 500 | Непредвиденная ошибка сервера |

## Структура проекта

| Каталог или файл | Ответственность |
|---|---|
| [controllers](WeldingService/app/controllers/) | CustomersController и OrdersController принимают HTTP-запросы и вызывают сервисы |
| [schemas](WeldingService/app/schemas/) | DTO задают формат запросов и ответов, проверяют поля и преобразуют данные |
| [services](WeldingService/app/services/) | CustomerService и OrderService выполняют бизнес-операции. OrderStatusRules проверяет переходы между статусами |
| [repositories](WeldingService/app/repositories/) | Операции с заказчиками и заказами, выборка очереди и проверка наличия работы в портфолио |
| [models](WeldingService/app/models/) | Customer, Order, Category, PortfolioWork, WorkPhoto и перечисление OrderStatus |
| [data](WeldingService/app/data/) | AppDbContext настраивает связи и ограничения. Сервисы сохраняют изменения через IUnitOfWork |
| [Migrations](WeldingService/Migrations/) | Версии схемы PostgreSQL |
| [Program.cs](WeldingService/Program.cs) | Подключение PostgreSQL, внедрение зависимостей, настройка JSON, маршрутов и обработки исключений |
| [WeldingService.Tests](WeldingService.Tests/) | Интеграционный тест репозиториев на xUnit |

Зависимости приложения перечислены в [WeldingService.csproj](WeldingService/WeldingService.csproj), тестовые пакеты — в [WeldingService.Tests.csproj](WeldingService.Tests/WeldingService.Tests.csproj).

## Интеграционный тест репозиториев

Создайте отдельную базу `welding_service_test`. В другом окне PowerShell из корня репозитория задайте её строку подключения и запустите тест.

```powershell
$env:WELDING_TEST_CONNECTION = "Host=localhost;Port=5432;Database=welding_service_test;Username=postgres;Password=YOUR_PASSWORD"
dotnet test .\WeldingService.Tests\WeldingService.Tests.csproj
```

Тест применяет миграции к тестовой базе, создаёт заказчика и проверяет создание, чтение, изменение и удаление заказа. В конце транзакция с тестовыми записями откатывается. Миграции сохраняются.
