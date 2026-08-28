# 038 XÂY DỰNG CHƯƠNG TRÌNH QUẢN LÍ GHI CHÚ VỚI LƯU FILE 

## Tóm tắt
- Dựng ứng dựng console có menu vòng lặp để người dùng chọn chức năng 

- Lưu nhiều ghi chú trong bộ nhớ `List<string>`

- Đọc dữ liệu cũ từ dile khi khởi động `StreamReader`, `File.Exists`

- Ghi dữ liệu từ file xuống file khi thoát `StreamWriter`

- Tìm kiếm ghi chú không phân biệt hoa/ thường với `StringComparison.OrdinalIgnoreCase`

- Bọc thao tác file trong `Try-Catch` và dùng `using` để chọn tài nguyên 

- Tổ chức code thành hàm nhỏ, mỗi hàm một việc 

## Thuật toán 
- [1] Bộ khung chương trình - menu và vòng lặp chính 

- [2] Thêm ghi chú mới và tự đánh dấu thời gian 
    - Lí do dùng `string.IsNullOrWhiteSpace(Note)` thay cho `Note !=`: chặn chuỗi rỗng lẫn chuỗi toàn dấu cách 

| Cách kiểm tra | Bắt được "" | Bắt được " " | Bắt được null | 
|---------------|-------------|--------------|---------------|
| `Note !=` | Có | Không | Crash (NullReference) | 
| `string.IsNullOrEmpty` | Có | Không | Có | 
| `string.IsNullOrWhiteSpace(Note)` | Có | Không | Có | 

- [3] Hiển thị tất cả ghi chú 

- [4] Tìm kiếm ghi chú không phân biệt hoa/ thường 
    - Dùng `IndexOf` và `StringComparison.OrdinalIgboreCase` để tìm chuỗi con và phân biệt hoa thường, nếu trả số `>=0` nghĩa là tìm thấy 

    - Biến cờ `bool Finded` là một mẫu rất hay gặp: ban đầu giả định “chưa thấy”, duyệt qua danh sách, hễ thấy thì bật cờ lên `true`. Sau vòng lặp, nếu cờ vẫn `false` thì báo “không tìm thấy”.

- [5] Xử lí file, lưu và tải dữ liệu (**) 
    - Mặc định `new StrweamWriter(NameFile)` sẽ GHI ĐÈ toàn bộ file cũ, không phải ghi nối thêm. 

    - Nếu muốn nối thêm, có thể dùng: `new StreamWriter(NAmeFile, append: true)` 

        - `StreamWriter` - Ghi text xuống File (mặc định: ghi đè) 

        - `StreamReader`: Đọc text từ File, từng dòng qua `ReadLine()` 

        - `File.Exists()`: Kiểm tra File tồn tại? (trước khi đọc) 

        - `using(...)`: Tự đóng File, giải phóng tài nguyên khi xong 

- [6] Xóa ghi chú theo thứ tự 
    - Chuỗi điều kiện ngắn mạch: `int.TryParse(...) && stt >= 1 && stt <= Count`. Nhờ ngắn mạch (short-circuit), nếu `TryParse` thất bại thì hai điều kiện sau không chạy - tránh dùng giá trị `stt` rác.

- [7] Mở rộng ghi chú bằng `Class` riêng 

## Tổng kết/ Lưu ý
- Luồng xử lí 

```txt
                    Main()
                      │
                      ▼
              ProgramNote.Running()
                      │
                      ▼
              DownloadDataFile()
                      │
                      ▼
                ┌───────────┐
                │  ShowMenu │
                └─────┬─────┘
                      │
                 nhập choice
                      │
          ┌───────────┼───────────┐
          ▼           ▼           ▼
       1 Add       2 Show       3 Find
          │           │           │
          └───────────┼───────────┘
                      │
                      ▼
                    4 Delete
                      │
                      ▼
                    5 Save
                      │
                      ▼
                    Exit
```

- Có một “bẫy” kinh điển khi làm việc với file: dữ liệu chưa được lưu. 

    - Trong chương trình này, ghi chú chỉ thực sự xuống file khi chọn `“5. Lưu và thoát”`. 
    
    - Nếu lỡ đóng cửa sổ console bằng nút X, hoặc máy mất điện - tất cả ghi chú mới thêm trong phiên đó bay sạch, vì chúng mới chỉ nằm trong List (RAM).

    - **Vì sao?** Vì `List<string> ListNote` sống trong bộ nhớ tiến trình. Khi tiến trình chết, RAM được trả về hệ điều hành, dữ liệu biến mất. File trên ổ cứng thì độc lập với tiến trình, nên nó “sống sót”.

- Một bẫy nữa liên quan đến `using`: 

    - Nếu quên `using` (hoặc quên gọi `writer.Close()`), dữ liệu có thể còn nằm trong `buffer (bộ đệm)` mà chưa thực sự ghi xuống đĩa. 
    
    - File mở ra trông như rỗng dù bạn “đã ghi”. 
    
    - `using` giải quyết triệt để vì nó gọi `Dispose()` - tự Flush (đẩy buffer xuống) và đóng file - ngay cả khi có exception. 
    
    - Đó là lý do ta luôn ưu tiên using cho mọi thứ “stream”.

## Những lỗi vô tri đã phát giác

| № | Lỗi | Toai đã làm gì? | Nguyên nhân | 
|---|-----|-----------------|-------------|
| 1 | `ListNoteExtend` chưa tồn tại | Dùng `foreach (NoteExtend note in ListNoteExtend)` | Đã tạo `NoteExtend` nhưng quên tạo `List<NoteExtend>` tương ứng | 
| 2 | `RenoveAt()` | Viết `ListNote.RenoveAt(STT - 1)` | 
Gõ nhầm tên method `RemoveAt()` |


- Lí do cần thêm `ListNote.Clear();` vào `static void DownloadDataFile()`? Tại sao cần `Clear()`???? 
    - `ListNote` đang nằm trong RAM

    ```csharp 
        static List<string> ListNote = new List<string>();
    ```

    - Còn `Note.txt` là File danh sách nằm trong ổ đĩa. 

    - [1] Khi gọi phương thức `DownloadDataFile()`. Code đang làm: 

    ```txt
        Note.txt
        ↓ đọc
        ListNote.Add(...)
        ↓
        ListNote
    ``` 
    - [2] Nếu `ListNote` đã có dữ liệu, nhưng cần gọi `DownloadDataFile()` lần nữa --> Code tự **Add** tiếp, chứ không thay dữ liệu cũ. Ví dụ: 

    ```txt
        Lần 1:
        ListNote = [A, B]

        Lần 2: / Gọi tiếp /
        DownloadDataFile()

        → Add A
        → Add B

        Kết quả:
        [A, B, A, B]   ← bị trùng
    ``` 

    - [3] Vì vậy, cần thêm chút, khi đó: "trước khi đọc dữ liệu vào file, cần xóa dữ liệu trong RAM (lần trước), rồi nạp lại" 

    ```csharp 
        static List<string> ListNote = new List<string>();
        {
            ListNote.Clear(); 

            // ... 
        }
    ```
