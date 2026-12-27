# Hylian Archive

[English](README.md) | [Português (BR)](README.pt-BR.md)

Um compêndio web de _The Legend of Zelda: Breath of the Wild_ e _Tears of the Kingdom_, com fotos, dicas, localização e um mapa interativo para cada criatura, monstro, material, equipamento e tesouro.

> 🚧 Em desenvolvimento, feito como projeto de estudo.

## Seções

| Jogo                 | Seção         | Rota    |
| -------------------- | ------------- | ------- |
| Breath of the Wild   | Sheikah Slate | `/botw` |
| Tears of the Kingdom | Purah Pad     | `/totk` |

## Tecnologias

- **Front-end:** Angular + TypeScript
- **Back-end:** ASP.NET Core Web API (C#)
- **Banco de dados:** EF Core + SQLite (PostgreSQL depois)
- **Mapa:** Leaflet com `CRS.Simple`

## Estrutura do repositório

```
hylian-archive/
├── frontend/   App Angular
├── backend/    ASP.NET Core Web API
├── data/       Arquivos JSON de seed
└── docs/       Diagramas (.drawio)
```

## Modelo de dados

```mermaid
erDiagram
    GAME ||--o{ ENTRY : "tem"
    CATEGORY ||--o{ ENTRY : "agrupa"
    GAME ||--o{ REGION : "tem"
    ENTRY ||--o{ ENTRY_LOCATION : "aparece em"
    REGION ||--o{ ENTRY_LOCATION : "contém"
    ENTRY ||--o{ ENTRY_DROP : "dropa"
    ITEM ||--o{ ENTRY_DROP : "é dropado por"
    ENTRY |o--o{ ITEM : "também é"
    ENTRY ||--o{ ENTRY_REGION : "costuma aparecer em"
    REGION ||--o{ ENTRY_REGION : "tem"
    ENTRY ||--o{ ENTRY_TRANSLATION : "é traduzida por"

    GAME {
        int Id PK
        string Slug "botw ou totk"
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
        int Layer "0 Céu, 1 Superfície, 2 Profundezas"
        double X "coordenada no mapa"
        double Y "coordenada no mapa"
    }
    ENTRY_TRANSLATION {
        int Id PK
        int EntryId FK
        string Language "ex.: pt-BR, UQ (EntryId, Language)"
        string Name
        string Description
    }
    ENTRY_DROP {
        int EntryId PK, FK "o monstro"
        int ItemId PK, FK "o item dropado"
    }
    ITEM {
        int Id PK
        string Name
        int EntryId FK "opcional: preenchido quando o item também é uma Entry"
    }
    ENTRY_REGION {
        int EntryId PK, FK
        int RegionId PK, FK "locais comuns, sem coordenadas"
    }
```

- **EntryRegion** lista as regiões onde uma `Entry` costuma aparecer (muitos-para-muitos, chave composta, sem coordenadas).
- **EntryLocation** guarda os pinos exatos de uma `Entry` no mapa: região, coordenadas e camada.
- **Item** é qualquer coisa que pode ser dropada. A maioria dos itens (como partes de monstro) não é entrada do compêndio, por isso o `EntryId` é opcional.
- **EntryDrop** liga uma `Entry` (o monstro) a um `Item` (o que ele dropa), com chave primária composta.
- **EntryTranslation** guarda o nome e a descrição traduzidos de uma `Entry`, uma linha por idioma. Se faltar a tradução, o texto em inglês é usado.

O diagrama editável está em [`docs/Hylian_Archive.drawio`](docs/Hylian_Archive.drawio).

## Como começar

Requisitos: Git, Node.js LTS, Angular CLI e .NET SDK LTS.

```bash
git clone https://github.com/oFelpex/hylian-archive.git
cd hylian-archive
```

As instruções para rodar a API e o front-end serão adicionadas conforme cada parte for construída.

## Aviso legal

Hylian Archive é um projeto de fã, sem afiliação ou endosso da Nintendo. _The Legend of Zelda_ e todos os nomes relacionados são marcas registradas da Nintendo.
