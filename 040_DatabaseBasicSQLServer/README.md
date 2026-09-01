# 040 TẠO DATABASE CƠ BẢN VỚI c# VÀ SQL SERVER 

## Tóm tắt
- Thiết lập chuỗi kết nối (connection string) từ C# đến Server

- Tại database mới bằng lệnh `CREATE DATABASE` qua `SqlCommand` 

- Tạo các bảng với cột, kiểu dữ liệu, khóa chính và ràng buộc cơ bản

- Kiểm tra tồn tại của database/bảng trước khi tạo (idempotent) 

- Đọc danh sách bảng và xử lí lỗi gọn gàng bằng `try-catch` 

- Nắm các best practices chống rò rỉ tài nguyên và chống SQL Ijnection 

## Thuật toán 
- [1] Thiết lập kết nối đến SQL Server 

- [2] Tạo Database mới 
    - Lệnh `CREATE DATABASE` được gửi thông qua `SqlCommand` , còn `ExecuteNonQuery()` là "nút thực thi"

    - `SqlConnection` - đường ống nối tới SQL Server (`Open()` để mở)

    - `SqlCommand` - tờ lệnh chứa câu SQL cần chạy 

    >  Đoạn `$"CREATE DATABASE {databaseName}"` ghép trực tiếp tên vào câu SQL - chỉ an toàn vì tên do bạn tự đặt cứng trong code. 
    >
    > TUYỆT ĐỐI đừng làm vậy với dữ liệu người dùng nhập vào (sẽ dính SQL Injection).

- [3] Tạo bảng trong Database 

| Từ khóa | Vai trò | 
|---------|---------| 
| `INT` | Số nguyên | 
| `NVARCHAR(n)` | Chuỗi Unicode tối đa n kí tự | 
| `DATE` | Ngày tháng | 
| `PRIMARY KEY` | Khóa chính - định danh duy nhất mỗi dòng | 
| `IDENTITY (1,1)` | Tự tăng từ 1, mỗi dòng +1 | 
| `NOT NULL` | Bắt buộc có giá trị | 
| `DEFAULT` | Giá trị mặc định nếu bỏ trống |  

- [4] Kiểm tra kết quả - đọc danh sách bảng 
    - Lệnh lấy dữ liệu về (`SELECT`) -> `ExecuteReader()`

    - Lệnh thay đổi (`CREATE/ INSERT/ UPDATE/ DELETE`) -> `ExecuteNonQuery()`

    - Lệnh chỉ cần 1 giá trị duy nhất (`COUNT(*)`) -> `ExecuteScalar()` 

- [5] Xử lí lỗi và kiểm tra tồn tại (idempotent - chạy 1 hay nhiều thì kết quả cũng như nhau, hệ thống không loạn)   

    ```txt 
        Idempotent - hiểu đơn giản: 
        
        [lần 1] -> bảng Student được tạo
        [lần 2] -> bảng đã tạo không tạo thêm 
        ...
        [lần n] -> vẫn có 1 bảng Student 
    ```
    - Hàm này được viết tổng quát thành 

    ```csharp
        CreateTableIfNotExists(
            connection,
            tableName,
            createQuery
        );
    ```
## Tổng kết/ Lưu ý
- Tóm tắt 

    ```txt
        C# App
            |
            |  1. SqlConnection(connStr)  --> mở "đường ống"
            v
        [ SQL Server ]
            |
            |  Database=master ──> CREATE DATABASE QuanLySinhVien   (tạo "tủ")
            |
            |  Database=QuanLySinhVien ──> CREATE TABLE SinhVien    (tạo "ngăn kéo")
            |                          └─> CREATE TABLE MonHoc
            |
            |  SELECT ... INFORMATION_SCHEMA.TABLES --> ExecuteReader (kiểm tra)
            v
        Kết quả: tủ + ngăn đã sẵn sàng chứa dữ liệu
    ```

## Những lỗi vô tri đã phát giác

| № | Lỗi | Toai đã làm gì? | Nguyên nhân | 
|---|-----|-----------------|-------------|
| 1 | `connection` không tồn tại trong context | Khai báo `connection` trong `using`, đóng `}` xong dùng biến bên ngoài | **Scope** biến chỉ tồn tại trong block `{}` nơi được khai báo | 
| 2 | `command` bị trung tên (CS0136) | Khai báo một `command` mới trong `command` đang bao scope | Scope lồng nhau, C# không cho phép local vảiable cùng tên khi scope chồng | 
| 3 | `{tableName}` và `{createQuery}` không được thay thế | dùng `@"..."` nhưng bên trong viết `{content}` | thiếu `$` trước `@"..."` | 
| 4 | Tạo `checkcommand` nhưng Reader chạy `command` | Viết `checkcommand` xong lại `command.ExecuteReader()` | Dùng nhầm biến | 
| 5 | Dùng `@DatabaseName` nhưng không truyền parameter | viết `AND TABLE_CATALOG = @DatabaseName` nhưng không truyền `.Parameter.Add...` | SQL có parameter nhưng C# chưa cung cấp giá trị | 