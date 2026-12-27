# Hylian Archive

[English](README.md) | [Português (BR)](README.pt-BR.md)

A web compendium for _The Legend of Zelda: Breath of the Wild_ and _Tears of the Kingdom_, with photos, tips, locations and an interactive map for every creature, monster, material, equipment and treasure.

> 🚧 Work in progress, built as a study project.

## Sections

| Game                 | Section       | Route   |
| -------------------- | ------------- | ------- |
| Breath of the Wild   | Sheikah Slate | `/botw` |
| Tears of the Kingdom | Purah Pad     | `/totk` |

## Tech stack

- **Front-end:** Angular + TypeScript
- **Back-end:** ASP.NET Core Web API (C#)
- **Database:** EF Core + SQLite (PostgreSQL later)
- **Map:** Leaflet with `CRS.Simple`

## Repository structure

```
hylian-archive/
├── frontend/   Angular app
├── backend/    ASP.NET Core Web API
├── data/       JSON seed files
└── docs/       Diagrams (.drawio)
```

## Data model

```mermaid
erDiagram
    GAME ||--o{ ENTRY : "has"
    CATEGORY ||--o{ ENTRY : "groups"
    GAME ||--o{ REGION : "has"
    ENTRY ||--o{ ENTRY_LOCATION : "appears in"
    REGION ||--o{ ENTRY_LOCATION : "contains"
    ENTRY ||--o{ ENTRY_DROP : "drops"
    ITEM ||--o{ ENTRY_DROP : "is dropped by"
    ENTRY |o--o{ ITEM : "is also"
    ENTRY ||--o{ ENTRY_REGION : "is commonly found in"
    REGION ||--o{ ENTRY_REGION : "has"
    ENTRY ||--o{ ENTRY_TRANSLATION : "is translated by"

    GAME {
        int Id PK
        string Slug "botw or totk"
        string Name
    }
    CATEGORY {
        int Id PK
        string Name "Creatures, Monsters, Materials, Equipment, Treasure"
    }
    ENTRY {
        int Id PK
        int GameId FK
        int CategoryId FK
        int Number
        string Name
        string Description
        string ImgUrl
    }
    REGION {
        int Id PK
        int GameId FK
        string Name "Hebra, Necluda, Akkala..."
    }
    ENTRY_LOCATION {
        int Id PK
        int EntryId FK
        int RegionId FK
        int Layer "0 Sky, 1 Surface, 2 Depths"
        double X "map coords"
        double Y "map coords"
    }
    ENTRY_TRANSLATION {
        int Id PK
        int EntryId FK
        string Language "e.g. pt-BR, UQ (EntryId, Language)"
        string Name
        string Description
    }
    ENTRY_DROP {
        int EntryId PK, FK "the monster"
        int ItemId PK, FK "the dropped item"
    }
    ITEM {
        int Id PK
        string Name
        int EntryId FK "nullable: set when the item is also an Entry"
    }
    ENTRY_REGION {
        int EntryId PK, FK
        int RegionId PK, FK "common locations, no coords"
    }
```

- **EntryRegion** lists the regions where an `Entry` is commonly found (many-to-many, composite key, no coordinates).
- **EntryLocation** stores exact map pins for an `Entry`: region, coordinates and layer.
- **Item** is anything that can be dropped. Most items (like monster parts) are not compendium entries, so `EntryId` is optional.
- **EntryDrop** links an `Entry` (the monster) to an `Item` (what it drops), with a composite primary key.
- **EntryTranslation** stores the translated name and description of an `Entry`, one row per language. If a translation is missing, the English text is used.

The editable diagram is in [`docs/Hylian_Archive.drawio`](docs/Hylian_Archive.drawio).

## Getting started

Requirements: Git, Node.js LTS, Angular CLI and .NET SDK LTS.

```bash
git clone https://github.com/oFelpex/hylian-archive.git
cd hylian-archive
```

Setup instructions for the API and the front-end will be added as each part is built.

## Disclaimer

Hylian Archive is a fan project and is not affiliated with or endorsed by Nintendo. _The Legend of Zelda_ and all related names are trademarks of Nintendo.
