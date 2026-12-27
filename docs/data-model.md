# Модель данных WeldingService

Документ описывает фактическую структуру предметных сущностей проекта и связи, настроенные средствами Entity Framework Core для PostgreSQL.

## Диаграмма структуры данных

Для более ровного и читаемого отображения используется UML-диаграмма классов Mermaid. Она показывает состав таблиц, ключевые поля и кратности связей между ними.

```mermaid
classDiagram
    direction LR

    class Customer {
        +int Id PK
        +string Name
        +string Phone nullable
        +string Email nullable
        +string VkProfile nullable
    }

    class Order {
        +int Id PK
        +int CustomerId FK
        +int? PortfolioWorkId FK
        +string Description
        +string? SiteAddress
        +decimal? AgreedPrice
        +DateTime CreatedAtUtc
        +DateOnly? PlannedStart
        +DateOnly? DueDate
        +OrderStatus Status
    }

    class Category {
        +int Id PK
        +string Title unique
    }

    class PortfolioWork {
        +int Id PK
        +int CategoryId FK
        +string Title
        +string? Description
    }

    class WorkPhoto {
        +int Id PK
        +int PortfolioWorkId FK
        +string ImagePath
        +int SortOrder
    }

    class OrderStatus {
        <<enumeration>>
        New
        Consultation
        Measurement
        Sketch
        Scheduled
        Manufacturing
        Painting
        Installation
        Completed
        Cancelled
    }

    Customer "1" --> "0..*" Order : оформляет
    PortfolioWork "0..1" <-- "0..*" Order : пример работы
    Category "1" --> "0..*" PortfolioWork : содержит
    PortfolioWork "1" --> "0..*" WorkPhoto : имеет
    Order ..> OrderStatus : статус
```

## Сущности

| Сущность / таблица | Назначение |
|---|---|
| `Customer` / `Customers` | Заказчик и его контактные данные. |
| `Order` / `Orders` | Заказ на изготовление металлоконструкции, его описание, стоимость, даты и статус. |
| `Category` / `Categories` | Категория, к которой относится пример работы в портфолио. |
| `PortfolioWork` / `PortfolioWorks` | Пример ранее выполненной работы. |
| `WorkPhoto` / `WorkPhotos` | Фотография, относящаяся к работе в портфолио. |

## Связи между сущностями

- **Customer — Order (1:N).** Каждый заказ относится к одному заказчику. У заказчика может быть несколько заказов. Удаление заказчика, на которого ссылаются заказы, запрещено правилом `Restrict`.
- **PortfolioWork — Order (1:N, необязательная ссылка со стороны заказа).** Заказ может ссылаться на один пример работы из портфолио или не ссылаться ни на один. При удалении работы ссылка в заказе устанавливается в `NULL` (`SetNull`).
- **Category — PortfolioWork (1:N).** Каждая работа портфолио относится к одной категории; категория может содержать несколько работ.
- **PortfolioWork — WorkPhoto (1:N).** Фотография относится к одной работе; у работы может быть несколько фотографий.

## Ограничения и особенности хранения

- `Category.Title` имеет уникальный индекс: названия категорий не должны повторяться.
- Для `Customer` задано ограничение `customer_contact`: должен быть заполнен хотя бы один контакт — `Phone`, `Email` или `VkProfile` (после удаления пробелов значение также не должно быть пустым).
- `Order.AgreedPrice` необязателен и хранится с точностью `numeric(14,2)`. Если значение указано, оно не может быть отрицательным.
- Если обе даты заказа указаны, `DueDate` не может быть раньше `PlannedStart`.
- Для `Order.PlannedStart` создан индекс.
- `Order.Status` хранит числовое значение перечисления `OrderStatus`.

## Статусы заказа

Перечисление `OrderStatus` содержит следующие значения:

`New` → `Consultation` → `Measurement` → `Sketch` → `Scheduled` → `Manufacturing` → `Painting` → `Installation` → `Completed`.

Также предусмотрен статус `Cancelled`. Перечисление задаёт допустимые значения статуса; отдельные правила допустимых переходов между статусами в базе данных не реализованы.
