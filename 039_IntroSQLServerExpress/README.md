# 039 LÀM QUEN VỚI SQL SERVER EXPRESS 

## Tóm tắt
- SQL Server Express là gì? 

- Cài đặt SQL Server Express (basic và custom)? 

- Cấu hình instance, chế độ xác thực tài khoản `sa`

- Dùng SSMS và đoạn C# để kiểm tra kết nối 

- Tạo database + bảng đầu tiên bằng cả T-SQL và C#

- Nguyên tắc cơ bản về bảo mật và quản lí tài nguyên cơ bản 

## Lí thuyết
### SQL Server Express
- SQL Server Express cung cấp nền tảng cở sở dữ liệu (CSDL), tích hợp với Visial Studio và hệ sinh thái .NET 

- SQL Server Express bản miễn phí, dung lượng tối đa 10GB dùng cho việc học tập và app nhỏ(khác với SQL Server bản trả phí) 

- Dùng SQL Server Management Studio (SSMS) để kết nối Server: bằng Server name, Authentication: SQL Server Authentication, Login: sa và pass đã cài.  

- Khi Server đã chạy nhưng đóng kết nối với bên ngoài, cần: 
    - [1] Mở cổng kết nối: 
        + Mở Windows Firewall 

        + Thêm rule cho port 1433 (cổng mặc định cho SQL Server) 

        + Cho phép kết nối từ xa nếu cần
    
    - [2] Cấu hình Server Configuration Manager 
        + Mở SQL Server Configuration Manager 
        
        + Bật TCP/Protocol 

        + Khởi động lại SQL Server Service 

- Lý do cần SQL Server? 
    - Giả sử, nếu có vài sinh viên tầm 20 người trở lại. Okey, cứ `File.ReadAllText("Student.csv")` --> nhanh gọn

    - Khi có 10.000 sinh viên hay vài nghìn đơn hàng hay hàng triệu khách hàng... thì làm sao? lúc này dùng `File CSV` rất khổ. 

    - -> SQL đã cứu được chúng ta lúc này. Lí do: 
        + SQL Server - Database Management System - DBMS. Hiểu đơn giản, hệ thống lưu trữ, tìm kiếm, thay đổi và quản lí dữ liệu. 

    - Hệ thống được nâng cấp

    ```txt
    Từ: C# -> student.csv 

    Thành: C# -> SQL Server -> database -> Table -> Data
    ```

> Nếu chỉ học trên một máy (localhost), thường chẳng cần đụng tới firewall. Phần này quan trọng khi muốn máy khác kết nối tới server của máy hiện tại.

## Thuật toán 
- [1] Kiểm tra cài đặt SQL 
    - `Database=master` - tạm kết nối vào database hệ thống `master` (luôn có sẵn) 

- [2] Tạo database đơn giản  
    - Có thể dùng T-SQL (ngôn ngữ database) trực tiếp từ Csharp 
    
    - Sử dụng T-SQL trong SSMS

    ```sql
        -- Tạo database mới
        CREATE DATABASE HocSinhDB;

        -- Sử dụng database vừa tạo
        USE HocSinhDB;

        -- Tạo bảng đầu tiên
        CREATE TABLE SinhVien (
            MaSV INT PRIMARY KEY IDENTITY(1,1),
            HoTen NVARCHAR(100) NOT NULL,
            NgaySinh DATE,
            DiemTB FLOAT
        );
    ```
    > IDENTITY(1,1) nghĩa là cột MaSV tự động đánh số, bắt đầu từ 1, mỗi dòng tăng 1 

    - Kiểm tra lại trong C#

## Tổng kết/ Lưu ý
- Một số hiểu lầm 

| № | ❌ Hiểu **Sai** | ✅ Hiểu **Đúng** | 
|---|------------------|------------------|
| 1 | Cài SQL Server Express = có giao diện quản lý database. | Express - engine chạy ngầm. Cần thêm SSMS riêng - giao diện quản lý. | 
| 2 | Phải dùng tài khoản `sa` cho ứng dụng cho tiện | `sa` có toàn quyền - cực kỳ nguy hiểm nếu lộ. Ứng dụng nên dùng tài khoản riêng với quyền hạn chế. | 
| 3 | Server=localhost; luôn đúng với mọi cài đặt | Nếu bạn cài instance tên SQLEXPRESS thì phải là localhost\SQLEXPRESS. Thiếu phần instance sẽ không kết nối được. |

- Tóm tắt lại kiến thức của bài - giới thiệu quản trị SQL Server 
```txt
                    BÀI SQL SERVER
                         │
       ┌─────────────────┼──────────────────┐
       ▼                 ▼                  ▼
   SQL Server          SSMS                C#
       │                 │                  │
   SQLEXPRESS        Windows Auth       SqlConnection
       │                 │                  │
   Mixed Mode         sa / Login        SqlCommand
       │                 │                  │
    Restart          Password             Scope
       │                 │                  │
       └─────────────────┼──────────────────┘
                         ▼
                StudentManagement
                         │
                         ▼
                       TABLE
```

## Những lỗi vô tri đã phát giác

| № | Lỗi | Toai đã làm gì? | Nguyên nhân | 
|---|-----|-----------------|-------------|
| 1 | `Change password failed for Login 'sa' – Error 15151` | Sửa password bằng GUI không thành công | GUI lúc đó không alter được `sa`; cần kiểm tra trực tiếp bằng SQL | 
| 2 | Code không nhận `SqlConnection` | Đã viết `using.Microsoft.Data.SqlClient` nhưng vấn lỗi | Project chưa có package, chưa cài thư viện :(( | 
| 3 | `Sqlconnection` ambiguous reference | Viết hẳn 2 thư viện `Microsoft.Data.SqlClient` và `System.Data.SqlClient` | Hai namespace cùng định nghĩa `Slqconnection`, cần xóa `System.Data.SqlClient` | 
| 4 | `connectionString.Open()` | Gọi `.Open()` trên `connectionString` | `connectionString` là string không phải connection | 
| 5 | `connectionString.ServerVersion` | Lấy Version từ `connectionString` | `string` làm gì có version | 
| 6 | `CS0642 Possible mistaken empty statement` | không hiểu tại sao có waming | Viết thừa dấu `;` sau `using (...)` | 
| 7 | `CREATE DATABASE StudentManagement` báo database đã tồn tại | Chạy thêm `CREATE DATABASE StudentManagement`lần 2, 3 | C# đã tạo database thành công trước đó | 
| 8 | Tưởng C# và SQL không tạo được database | Chạy C# xong, chạy sang SSMS kiểm tra lại | Nhưng quên `refresh` Object Explorer | 


- Hiểu lầm, cơ chế kết nối C# và SQL Server, ý nghĩa dòng code sau: 

    ```csharp
        string connectionString =
            @"Server=localhost\SQLEXPRESS; 
            Database=StudentManagement; 
            User Id=sa; Password=...; 
            TrustServerCertificate=True";
    ``` 

    - Đây vẫn là dòng code C#, không phải ngôn ngữ SQL. Nhưng nhiệm vụ của câu này: gửi mệnh lệnh, tôi muốn kết nối với SQL Server nào, database nào và dùng tài khoản nào. 

- SSMS - công cụ hỗ trợ con người giao tiếp với SQL Server. 

- Tóm lại, lí do cần SQL Server? Toai đang làm mọi thứ trên máy của mình, tức máy local. 

    ```txt
        Máy Local
        │
        ├── Visual Studio
        │     └── C# project 
        │
        ├── SSMS
        │     └── công cụ quản lý
        │
        └── SQL Server Express
            └── nơi database thực sự sống
    ```
    - Với Hệ sinh thái C#/.NET hoặc ứng dụng thực tế 

     ```txt
            User
            │
            ▼
            Frontend
            │
            ▼
            Backend - C#
            │
            ├── Business Logic
            │
            └── Database Access
                    │
                    ▼
                SQL Server
    ```
    - User - người dùng, làm việc với ứng dụng qua frontend - giao diện 

    - C# - công cụ viết ra ứng dụng/ chương trình 

    - SQL Server - nơi lưu trữ và quản lí dữ liệu 

    - Database - Kho lưu trữ dữ liệu thuộc SQL Server 

    - Table - bảng dữ liệu thuộc Database

    - T-SQL - ngôn ngữ để yêu cầu SQL Server thao thác 

    - `SqlConnection` + `SqlCommand` = cách C# nói chuyện với Server 

    - Keyword viết HOA, tên database/table/column viết theo convention của project. (không phải quy tắc bắt buộc nhưng giúp dễ đọc). 

## Cheat sheet ghi nhớ 

| № | T-SQL | Mục đích | 
|---|-------|----------|
| 1 |   `CREATE DATABASE` | tạo database | 
| 2 | `USE` | chọn database | 
| 3 | `DROP DATABASE` | xóa database | 
| 4 | `CREATE TABLE` | tạo bảng | 
| 5 | `INSERT INTO` | thêm dữ liệu | 
| 6 | `SELECT` | đọc dữ liệu | 
| 7 | `UPDATE` | sửa dữ liệu | 
| 8 | `DELETE` | xóa dữ liệu | 
| 9 | `WHERE` | lọc dữ liệu | 
| 10 | `ORDER BY` | sắp xếp | 
| 11 | `LIKE` | tìm kiếm | 
| 12 | `COUNT()` | đếm | 
| 13 | `AVG()` | trung bình | 
| 14 | `MIN()/ MAX()` | nhỏ nhất/ lớn nhất | 
| 15 | `GROUP BY` | gom nhóm | 
| 16 | `HAVING` | lọc nhóm | 
| 17 | `JOIN` | nối bảng | 
| 18 | `AFTER TABLE` | sửa cấu trúc bảng | 
| 19 | `BEGIN TRANSACTION` | giao dịch | 
| 20 | `COMMIT` | xác nhận | 
| 21 | `IF` / `ELSE` | nếu - thì, giống `if`/ `else` của C# | 
| 22 | `FROM` | Lấy từ đâu? , gần soure C# | 
| 23 | `EXISTS` | kiểm tra có tồn tại không? | 
| 24 | `NOT EXISTS` | không tồn tại, tương đương `!Exists()` | 
| 25 | `PRIMARY KEY` | khó định danh | 
| 26 | `IDENTITY` | tự tăng ID | 
| 27 | `NOT NULL` | không được rỗng, gần `validation` | 
| 28 | `PRINT` | in thông tin, giống `Console.WriteLine()` | 
| 29 | `;` | kết thúc statement (không khác C#) |

- Cấu trúc: Nếu... thì... 

        ```txt
        IF điều_kiện
        BEGIN
            câu_lệnh_1
            câu_lệnh_2
        END
        ``` 

    - Cụ thể

        ```sql 
        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StudentManagement')
        BEGIN 
            CREATE DATABASE StudentManagement;
            PRINT 'Database StudentManagement đã được tạo thành công.';
        END
        ```
    
    - Khối lệnh `BEGIN... END` dùng để gom nhiều lệnh thành một block, giống `{ }` trong C#. 

    - Cấu trúc `SELECT` 

        ```sql
            SELECT * 
            FROM sys.databases 
            WHERE name = 'StudentManagement'
        ``` 

    có thể hiểu 

        ```txt
            SELECT - Cần lấy cái gì? 
            ↓
            FROM  - Lấy ở đâu? 
            ↓
            WHERE - Điều kiện để chọn? 
        ``` 