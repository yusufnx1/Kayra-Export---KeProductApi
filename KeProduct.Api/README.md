# Product API

Bu proje, basit bir ürün yönetimi için katmanlı mimari ile geliştirilmiş bir ASP.NET Core Web API uygulamasıdır.

---

## 📐 Mimarî Yapı


- **Domain**
  - `Product` entity
- **Application**
  - DTO'lar (`ProductDto`, `ProductCreateDto`)
  - Arayüzler (`IProductRepository`, `IProductService`)
  - İş mantığı (`ProductService`)
- **Infrastructure**
  - `AppDbContext` (EF Core DbContext)
  - `ProductRepository` (EF tabanlı repository)
  - `ExceptionMiddleware` (Global hata yönetimi)
- **API**
  - `ProductsController` (CRUD endpoint'leri)

---

## 🛠️ Kullanılan Teknolojiler

- .NET 9 Web API
- Entity Framework Core (SqlServer & Migrations)
- Swagger (Swashbuckle)
- Dependency Injection (DI)
- Async/Await pattern
- Katmanlı mimari
- Global Exception Handling (Middleware)

---

## 🧷 Veritabanı Migration İşlemleri

EF Core migration işlemleri aşağıdaki şekilde yapılmıştır:

```Package Manager Console
Add-Migration InitialCreate
Update-Database
