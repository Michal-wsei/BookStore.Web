| Element schematu | Wynik w kodzie | Uwagi |
|---|---|---|
| nazwy `book_id`, `publisher_name` | `BookId`, `PublisherName` + `HasColumnName(...)` | Mapowanie snake_case z bazy na PascalCase w C# |
| kolumny bez `NOT NULL` | `string?`, `int?` | Typy dopuszczające `null` |
| `publication_date DATE` | `DateOnly?` | W SQLite data jest tekstem; EF mapuje na `DateOnly` |
| `book_author` (2 kolumny klucza) | brak klasy; `Book.Authors` i `Author.Books` | Automatyczna relacja N:M |
| `book_id INTEGER PRIMARY KEY` | `ValueGeneratedNever()` | Zmieniamy na `ValueGeneratedOnAdd()` w klasie częściowej |
| klucze obce `NO ACTION` | `ClientSetNull` | Działa tylko na śledzonych encjach |
| `partial class` / `OnModelCreatingPartial` | miejsca na własny kod | Nie nadpisują się przy `scaffold --force` |
| `virtual` przy nawigacjach | `public virtual BookLanguage? Language` | Wymagane dla lazy loading proxies |
