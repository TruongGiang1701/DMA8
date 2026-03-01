# ĐỀ THI THỰC HÀNH: ADVANCED ASP.NET CORE WEB SERVICES

**Thời gian: 90 phút | Tổng điểm: 10**

### 1. Thiết lập Cấu trúc & Cơ sở dữ liệu (4.0 điểm)

**Khởi tạo Project (0.5đ):**
- Tạo dự án **ASP.NET Core Web API** với tên `LibraryAPI`. Cấu hình Swagger để kiểm thử.

**Định nghĩa Models - Code First (2.0đ):**
- **Lớp Author (Tác giả):** `AuthorID` (PK), `FullName`, `Biography`.
- **Lớp Book (Sách):** `BookID` (PK), `Title`, `ISBN` (Unique), `PublishedDate`, `Price`.
- **Lớp Category (Thể loại):** `CategoryID` (PK), `CategoryName`. (Mối quan hệ 1-N với Book).
- **Lớp BookAuthor (Bảng trung gian):** Kết nối `Book` và `Author` (Một cuốn sách có thể có nhiều tác giả và ngược lại).

**Cấu hình Database & Fluent API (1.5đ):**
- Sử dụng **Fluent API** trong `DbContext` để cấu hình khóa chính phức hợp cho bảng `BookAuthor`.
- Sử dụng Migration để tạo cơ sở dữ liệu `LibraryDB` trên SQL Server.

---

### 2. Repository Pattern & DTO (2.0 điểm)

**Triển khai Repository (1.0đ):**
- Tạo `IGenericRepository<T>` với các phương thức CRUD cơ bản.
- Viết lớp `BookRepository` kế thừa từ Generic nhưng bổ sung thêm phương thức: `GetBooksByCategory(int categoryId)`.

**Data Transfer Objects - DTO (1.0đ):**
- Tạo `BookDTO` (Chỉ chứa Title, CategoryName và danh sách tên các Author) để trả về cho Client.
- Mục tiêu: Không làm lộ các ID hệ thống và tránh lỗi vòng lặp (Circular Reference) khi trả về JSON.

---

### 3. Phát triển Web API Services (4.0 điểm)

**Triển khai BookController (3.0đ):**
1. **GetBooks (GET):** Trả về danh sách `BookDTO`. Hỗ trợ lọc theo giá (`minPrice`, `maxPrice`).
2. **GetBookById (GET):** Trả về chi tiết sách kèm theo thông tin thể loại và các tác giả liên quan.
3. **CreateBook (POST):** Tiếp nhận thông tin sách mới. Nếu `ISBN` đã tồn tại, trả về `400 Bad Request`.
4. **UpdateBookPrice (PATCH):** Chỉ cập nhật giá tiền của sách.

**Xử lý Logic & HTTP Status (1.0đ):**
- Phải kiểm tra `ModelState.IsValid` trước khi xử lý.
- Trả về đúng mã trạng thái: `201 Created` khi thêm mới thành công, `404 Not Found` nếu không tìm thấy ID.

---

### Bảng phân bổ điểm
- Phần 1: 4.0 điểm
- Phần 2: 2.0 điểm  
- Phần 3: 4.0 điểm
