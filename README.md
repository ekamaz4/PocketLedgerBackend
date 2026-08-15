# PocketLedger

Kişisel gelir-gider takibi için bir Web API. Kategoriler ve işlemler üzerinden CRUD sunar; asıl fark rapor tarafında: aylık gelir/gider/net özeti ve kategori bazlı toplamlar LINQ aggregation ile üretilir.

FluentValidation kuralları da sıkı — tutar, tarih ve kategori tipi uyumsuzlukları istek kabul edilmeden yakalanır.

## Çözüm yapısı

| Proje | Sorumluluk |
|-------|------------|
| `PocketLedger.API` | Controllers, Swagger, `ApiResponse`, exception middleware |
| `PocketLedger.Business` | Servisler, DTO'lar, FluentValidation, AutoMapper, rapor aggregation |
| `PocketLedger.Data` | `AppDbContext`, repository'ler, seed |
| `PocketLedger.Entities` | Domain modelleri ve enum'lar |
| `PocketLedger.Tests` | Rapor aggregation birim testleri |

## Teknolojiler

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core + SQLite
- AutoMapper + FluentValidation
- Swashbuckle (Swagger)
- xUnit, Moq, FluentAssertions

## Çalıştırma

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project PocketLedger.API
```

Swagger:

- https://localhost:7136/swagger
- http://localhost:5117/swagger

İlk çalıştırmada `pocketledger.db` oluşur. Seed kategorileri: Maaş, Serbest Çalışma, Yiyecek, Ulaşım, Kira, Eğlence. Ocak–Nisan 2026 aralığında örnek işlemler de yüklenir. Aylık raporlarda ay isimleri Türkçe döner (`Ocak`, `Şubat`, …).

## Endpoint'ler

### Kategoriler

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/api/categories` | Tüm kategoriler |
| GET | `/api/categories/{id}` | Detay |
| POST | `/api/categories` | Oluştur |
| PUT | `/api/categories/{id}` | Güncelle |
| DELETE | `/api/categories/{id}` | Sil |

### İşlemler

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/api/transactions?from=&to=&categoryId=&type=` | Filtreli liste |
| GET | `/api/transactions/{id}` | Detay |
| POST | `/api/transactions` | Oluştur |
| PUT | `/api/transactions/{id}` | Güncelle |
| DELETE | `/api/transactions/{id}` | Sil |

Liste query parametreleri:

- `from` / `to` — `OccurredAt` tarih aralığı
- `categoryId` — kategori filtresi
- `type` — `Income` veya `Expense`

### Raporlar

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/api/reports/monthly?year=2026` | Aylık gelir, gider, net |
| GET | `/api/reports/by-category?from=&to=` | Kategori toplamları ve adetler |

## Doğrulama kuralları

- Tutar **0'dan büyük** olmalı
- `OccurredAt` **gelecekte olamaz**
- Kategori zorunlu ve mevcut olmalı
- İşlem tipi, seçilen kategorinin tipiyle **aynı** olmalı (gelir kategorisine gider yazılamaz)

## Örnek istekler

```http
POST /api/categories
Content-Type: application/json

{ "name": "Kahve", "type": "Expense", "color": "#8B4513" }
```

```http
POST /api/transactions
Content-Type: application/json

{
  "categoryId": 3,
  "amount": 12.50,
  "type": "Expense",
  "note": "Latte",
  "occurredAt": "2026-04-10T10:00:00Z"
}
```

```http
GET /api/reports/monthly?year=2026
GET /api/reports/by-category?from=2026-01-01&to=2026-04-30
```

Başarılı yanıtlar ortak zarfta döner:

```json
{
  "success": true,
  "message": null,
  "data": { },
  "errors": null
}
```

## Bu projede öne çıkanlar

- LINQ ile aylık ve kategori raporları
- Tip uyumlu kategori / işlem validasyonu
- Katmanlı yapı + birim testli aggregation mantığı
