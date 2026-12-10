# ER-діаграма Marketplace

```mermaid
erDiagram
    USERS ||--o{ LISTINGS : "продає"
    CATEGORIES ||--o{ LISTINGS : "містить"
    USERS ||--o{ FAVORITES : "додає"
    LISTINGS ||--o{ FAVORITES : "обрано"
    LISTINGS ||--o{ MESSAGES : "стосується"
    USERS ||--o{ MESSAGES : "надсилає"
    USERS ||--o{ MESSAGES : "отримує"

    USERS {
        int Id PK
        string Email UK
        string DisplayName
        string Role
        datetime CreatedAt
    }

    CATEGORIES {
        int Id PK
        string Name
        string Slug UK
    }

    LISTINGS {
        int Id PK
        string Title
        string Description
        decimal Price
        string Status
        datetime CreatedAt
        int SellerId FK
        int CategoryId FK
    }

    FAVORITES {
        int UserId PK, FK
        int ListingId PK, FK
        datetime CreatedAt
    }

    MESSAGES {
        int Id PK
        int ListingId FK
        int SenderId FK
        int RecipientId FK
        string Body
        datetime SentAt
    }
```

Ролі користувача (Role): Admin, Seller, Buyer.
Статуси оголошення (Status): Draft, Published, Sold, Archived.
