# LibraryAPI - ASP.NET Core Web API

## Chạy ứng dụng

```bash
cd LibraryAPI
dotnet run
```

Ứng dụng chạy tại: **http://localhost:5137**

Swagger UI: **http://localhost:5137/swagger**

## Chuỗi kết nối Database

Mặc định sử dụng SQL Server LocalDB. Chỉnh sửa `appsettings.json` nếu cần:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

## API Endpoints

| Method | Endpoint | Mô tả |
|--------|----------|-------|
| GET | /api/books?minPrice=&maxPrice= | Danh sách BookDTO, lọc theo giá |
| GET | /api/books/{id} | Chi tiết sách theo ID |
| POST | /api/books | Thêm sách mới (400 nếu ISBN trùng) |
| PATCH | /api/books/{id}/price | Cập nhật giá sách |

## Ví dụ CreateBook (POST)

```json
{
  "title": "Tên sách",
  "isbn": "978-1234567890",
  "publishedDate": "2024-01-01",
  "price": 99.99,
  "categoryID": 1,
  "authorIDs": [1, 2]
}
```

Dữ liệu seed: 3 Categories (ID 1-3), 2 Authors (ID 1-2).
