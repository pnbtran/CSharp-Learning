# 041 VIẾT TRUY VẤN SELECT CƠ BẢN VỚI C# VÀ SQL SERVER 

## Tóm tắt
- Thực hiện kết nối C# và SQL Server bằng `Sqlconnection` 

- Viết câu lệnh `SELECT` cơ bản (lấy tất cả các cột và lấy cột cụ thể)

- Lọc dữ liệu bằng `WHERE`, sắp xếp bằng `ORDER BY`, giới hạn `TOP` 

- Đọc kết quả và trả về bằng `SqlDataReader` 

- Xử lí lỗi an toàn bằng `try-catch` và `SqlException`

## Thuật toán 
- Cài đặt môi trường `System.DataClient` 

- Tạo kết nối đến Server bằng `string connectionString`

- Cấu trúc câu lệnh SELECT cơ bản `SELECT [cột] FROM [bảng]` - chọn cái gì, từ đâu 

    ```csharp 
        string query = "SELECT * FROM Student" 

        // Dấu * nghĩa là lấy tất cả các cột (nhược điểm: lãng phí và chậm) 
    ```

- Chọn một cột cụ thể

    ```csharp 
        string query = "SELECT StID, FullName, DoB, Sex FROM Student" 

        // Nhanh và gọn hơn chọn tất cả 
    ```

- Thực thi truy vấn SELECT: gửi yêu cầu và nhận kết quả bằng `SqlConnection` (đường dây) - `SqlCommand` (câu lệnh) - `SqlReader` (đầu đọc)  

- **Các mệnh đề SELECT** 
    - Mệnh đề **WHILE** - bộ lọc chỉ lấy dòng thỏa điều kiện và bỏ phần còn lại 

    ```csharp 
        string query = "SELECT StID FullName Grade FROM Student WHERE Grade >= 8.0";

        string query = "SELECT * FROM Student WHERE Sex = Female";  

        // Có thể kết hợp nhiều điều kiện bằng AND hoặc OR
        string query = "SELECT * FROM Student WHERE Sex = Female AND Grade >= 8.0" 
    ```
    
    - Mệnh đề **ORDER** - sắp xếp kết quả, `ASC` - tăng dần và `DESC` - giảm dần 

    ```csharp 
        string query = "SELECT StID, FullName, Grade FROM Student ORDER BY DESC"; 

        string query = "SELECT * FROM Student ORDER BY FullName DESC, Grade ASC";
    ```

    - Mệnh đề **TOP** - giới hạn số dòng trả về

    ```csharp 
        // Chọn lấy 5 sinh viên đầu tiên
        string query = "SELECT TOP 5 * FROM Student"; 

        string query = "SELECT TOP 10 PERCENT * FROM Student ORDER BY Grade DESC"; 
    ```

- Kết quả màn hình Console của C#
![Kết quả chương trình C#](images/01ResultCSharp.png)

- Kết quả truy vấn SQL Server
![Kết quả truy vấn SQL Server](images/02ResultDatabaseSt.png)

## Tổng kết/ Lưu ý 
### Tóm tắt

```txt
    ┌─────────────────────────────────────────────┐
    │   C# App                                      │
    │                                               │
    │  1. SqlConnection  ──Open()──►  SQL Server    │
    │  2. SqlCommand ("SELECT ...")  ──────────►    │
    │  3. ExecuteReader()  ◄────  SqlDataReader     │
    │  4. while(reader.Read()) { đọc từng dòng }    │
    │  5. using { } ──► tự Dispose() đóng kết nối   │
    └─────────────────────────────────────────────┘

    SELECT cột  FROM bảng  WHERE lọc  ORDER BY sắp  TOP n
    └─ chọn ──┘ └─ ở đâu ┘ └─ đk ──┘ └── xếp ───┘ └ giới hạn
```

- Một số toán tử SQL
    - `AND` - Trả về `true` nếu tất cả giá trị đều đúng

    - `OR` - Trả về `true` nếu ít nhất 1 điều kiện đúng

    - `NOT` - Phủ định một điều kiện

    - `BETWEEN` - Chọn giá trị trong một khoảng xác định 

    - `LIKE` - Tìm kiếm mẫu trong chuỗi 

- **Các bước trong một truy vấn SELECT**: 
    -1 - Xác định bảng và cột cần truy vấn
    
    2 - Áp dụng điều kiện lọc với WHERE (nếu có)

    3 - Nhóm dữ liệu với GROUP BY (nếu có)

    4 - Sắp xếp kết quả với ORDER BY (nếu có)

    5 - Thực thi truy vấn và nhận kết quả

### Lưu ý số 1: 
-  Nếu: viết `connection.Open()` rồi `connection.Close()` thủ công mà không có `using`. Một exception ở giữa = kết nối không bao giờ đóng = rò rỉ. 

- `Using` giải quyết lỗi rò rỉ vì, khi chương trình chạy khỏi khối `{ }` thì `using` tự động gọi `Dispose()` để đóng kết nối ngay cả khi có exception giữa chừng. 
### Lưu ý số 2 

- Kiểm tra `reader.HasRows` trước khi đọc để xử lý mượt trường hợp không có dữ liệu. 

- Thần chú: **“S-F-W-O-T”*** - Select cột → From bảng → Where lọc → Order by sắp xếp → Top giới hạn. Đọc xuôi từ trên xuống đúng thứ tự viết câu lệnh!

| Hiểu sai | Hiểu đúng |
|----------|-----------|
| Cứ `SELECT *` cho nhanh, khỏi gõ tên cột chi cho cực | `SELECT *` có nguy cơ kéo cột thừa, dễ vỡ khi cấu trúc dữ liệu đổi (nguy cơ lãng phí và chậm) |
| Gọi `command.ExecuteReader()` là đã đọc được dữ liệu | `ExecuteReader()` chỉ trả về con trỏ, cần gọi thêm `reader.Reader()` trong vòng lặp để thực sự đọc từng dòng | 

## Những lỗi vô tri đã phát giác

| № | Lỗi | Toai đã làm gì? | Nguyên nhân | 
|---|-----|-----------------|-------------|
| 1 | `Invalid object name 'Student'` | Viết `Select... FROM Student` rồi chạy trong C# | C# kết nối với `master`, trong khi bảng Student nằm trong database StudentManagement | 
| 2 | Xác định nhầm cấu trúc bảng | Viết `query` với tiêu đề mới | quên tiêu đề bảng đã tạo trong bài `040` | 
| 3 | SQL Server trả đúng Trần Thị B – 9.20 nhưng C# vẫn trả Nguyễn Văn A – 8.50 | Sửa `query` trong SSMS nhưng quên sửa `query3` trong C# | SQL trong SSMS và SQL trong chuỗi C# là *2 thứ độc lập* | 
| 4 | Không biết ảnh Markdown hiển thị | Dán nguyên đường dẫn ảnh vào file.md | Markdown cần đường dẫn tương đối trong project/repository, không phải đường dẫn ổ đĩa cá nhân | 