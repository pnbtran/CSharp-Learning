# 037 MÃ HÓA VÀ GIẢI MÃ CHUỖI CƠ BẢN 

## Tóm tắt
- Mã hóa (endcoding) và giải mã (decoding) khác gì nhau? 

- Cài đặt mật mã Caesar  

- Kết hợp nhiều thuật toán để tăng độ rối 

- Dùng bảng thay thế tuỳ chỉnh (substitution cipher) 

## Thuật toán 
### Mã hóa và giải mã 
- **Mã hóa (Endcoding/ Encryption)** chuyển thông tin từ dạng đọc được (plaintext) sang dạng không đọc được (ciphertext) để bảo vệ 

- **Giải mã (Decoding/ Decryption)** quá trình ngược lại, đưa ciphenrtext ngược về plaintext 

### Mật mã Caesar - dịch chuyển kí tự 
- Ý tưởng: mỗi chữ cái nhảy về phía trước một số bước cố định trong bản chữ cái. Vong này chính là phép chia lấy dư `%26` (?)

- Công thức cho một chữ cái `(ch + shift - offet) %26 + offset`, trong đó `offset` là chữ `A` (viết hoa) hoặc `a` (Viết thường) 

- Khi đó, `Class CaecsarCipher` được tổ chức: 
```txt
NormalizeShift() - private, chỉ cho phép sử dụng trong class
       └── Chỉ lo chuẩn hóa shift

Encrypt()
       └── Chỉ lo mã hóa

Decrypt()
       └── Chỉ lo giải mã
```
- Lý do cần `private NormalizeShift`: chuẩn hóa shift trước khi mã hóahóa/giải mã? 
    + Xử lí trường hợp ngoại lệ: giá trị âm, lớn hơn 26.

    + Chuẩn hóa về khoảng 0-25 bằng phép modulo 26, đưa mọi giá trị `shift` về một giá trị tương đương trong khoảng 0-25.

    + **Cơ chế**: `shift = ((shift % 26) + 26) % 26;` - Giải thích: lấy phần dư theo 26 để loại bỏ các vòng dịch chuyển đầy đủ của bảng chữ cái, cộng 26 và lấy modulo lần nữa để đưa kết quả âm về khoảng 0-25.

    + Ví dụ: 
    
    ```txt
    shift = -59
    → (-59 % 26) = -7
    → -7 + 26 = 19
    → 19 % 26 = 19

    Khi đó: -59 = 19 (mod 26)

    Tức là: dịch -59 vị trí ttương đương với dịch +19 vị trí
    ```

### Mã hóa đảo ngược chuỗi
- Loại đơn giản, chỉ cần viết chuỗi ngược từ phải sang trái. VD: ngon -> nogn chẳng hạn.

- `Array.Reverse` cho phép sửa trực tiếp mảng `charArray`, không trả về mảng mới. Nên sau đó cần `string(CharArray)` để gom lại thành chuỗi.

### Kết hợp nhiều phương pháp 
- Ý tưởng: tăng độ khó bằng cách đảo ngược trước và Caesar sau. 

- Quy tắc khi chồng nhiều bước: giải mã = đảo ngược thứ tự mã hóa

- Mã hóa A -> B, giải mã phải là B'(-1) -> A'(-1). Nhầm thứ tự là ra chuỗi rác. 

### Kiểm tra đầu vào (Validation) 
- Đừng tin người dùng tuyệt đối, user có thể bỏ trống, nhập nguyên "cuốn tiểu thuyết" vào hoặc nhập sai phạm vi .v.v --> tách thêm 1 lớp kiểm tra 

### Bảng thay thế tùy chỉnh (Substitution) 
- Caesar dịch đều mọi chữ cùng 1 bước. 

- Substitution cipher "tự do" hơn, do người xây dựng có thể tự định nghĩa bảng tra cứu 

### Thêm Menu tương tác
- Gói tất cả thành Menu 

### Cấu trúc tổng chương trình 
 
```txt
    Program
    │
    ├── CaesarCipher
    │   ├── NormalizeShift()
    │   ├── Encrypt()
    │   └── Decrypt()
    ├── ReverseCipher
    │   ├── Encrypt()
    │   └── Decrypt()
    ├── CombinedCipher
    │   ├── Encrypt()
    │   └── Decrypt()
    ├── CustomSubstitutionCipher
    │   ├── Encrypt()
    │   └── Decrypt()
    ├── Interactive
    │   ├── Running()
    │   ├── CheckResult()
    │   ├── RunCaesarCipher()
    │   ├── RunReverseCipher()
    │   ├── RunCombinedCipher()
    │   └── RunCustomSubstitutionCipher()
    └── Main()
        └── Interactive.Running()
``` 
> Mình cảm thấy chương trình chạy hơi lag nếu mình ném nguyên đoạn giới thiệu dài. Giai đoạn hiện tại, tạm thời mình chưa có ý định tối ưu hơn :((( 

## Tổng kết/ Lưu ý
- Tóm tắt: 

```txt
   "Xin chao"  (plaintext)
        │
        │  Encrypt(shift = 3)
        ▼
   "Alq fkdr"  (ciphertext)
        │
        │  Decrypt(shift = 3)  ==  Encrypt(26 - 3)
        ▼
   "Xin chao"  (plaintext - về như cũ!)

  Kết hợp:  Plain ──Reverse──▶ ──Caesar──▶ Cipher
            Cipher ──Caesar⁻¹──▶ ──Reverse──▶ Plain  (ngược thứ tự)
``` 
- Mã hoá: biến plainText thành cipherText theo quy tắc khóa từng loại 

- Giải mã: Đảo ngược quy trình mã hóa, từ cipherText để nhận lại plainText 

- Caesar: dịch mỗi chữ cái (kí tự) đi một khoảng `shift` bước, vòng lại bằng `%26`

- Reverse: đảo ngược chuỗi

- Substitution: tra bảng kí tự (được định nghĩa), thay 1-1

- Kết hợp: chồng nhiều bước, giải mã thì làm ngược lại (trong bài đảo ngược + Caesar) 

- `char.IsLetter`: lọc lấy chữ cái, giữ nguyên dấu, số, khoảng trắng

## Lỗi vô tri đã phát giác

| № | Lỗi | Toai đã làm gì? | Nguyên nhân | 
|---|-----|-----------------|-------------|
| 1 |  `shift` bị unassigned local variable | Khai báo `int shift` rồi gọi `Encrypt(input, shift)` trong khi đoạn nhập `shift` đang bị comment | C# bắt buộc biến local phải được gán giá trị trước khi sử dụng | 
| 2 | `while (!continueRunning)` | Viết ngược điều kiện vòng lặp | `continueRunning = true` mà lại yêu cầu `!true → false`, menu không chạy | 
| 3 | `return[i] = ch` trong `CustomSubstitutionCipher` | Muốn giữ nguyên ký tự không mã hóa nhưng viết `return[i] = ch` | return dùng để trả giá trị khỏi method, không phải truy cập phần tử mảng. Phải là `result3[i] = ch` | 
| 4 | Gọi `CaesarCipher.Decrypt()` thiếu `shift` | Viết `Decrypt(encryptedCaesar)` | Method được định nghĩa là `Decrypt(string cipherText, int shift)` nên bắt buộc truyền đủ 2 tham số |
