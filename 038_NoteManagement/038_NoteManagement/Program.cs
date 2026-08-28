using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _038_NoteManagement
{
    internal class Program
    {
       class ProgramNote
        {
            static List<string> ListNote = new List<string>();
            static string NameFile = "Note.txt";

            public static void Running()
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;

                // Tải dữ liễu cũ khi khởi động 
                DownloadDataFile();

                bool continueRunning = true;

                while (continueRunning)
                {
                    ShowMenu();
                    Console.Write("\nChọn chức nănng (1-5): ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddNote();
                            break;

                        case "2":
                            ShowAllNote();
                            break;


                        case "3":
                            FindNote();
                            break;

                        case "4":
                            ClearNote();
                            break;

                        case "5":
                            SaveData();
                            continueRunning = false;
                            Console.WriteLine("\nDữ liệu đã được lưu và thoát chương trình");
                            break;

                        default:
                            Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại!");
                            break;
                    }

                    Console.WriteLine("\nNhấn một phím bất kỳ để tiếp tục... ");
                    Console.ReadKey();
                }
            }

            static void ShowMenu()
            {
                
                Console.Clear(); 

                Console.WriteLine("CHƯƠNG TRÌNH QUẢN LÍ GHI CHÚ");
                Console.WriteLine("1 - Thêm ghi chú mới");
                Console.WriteLine("2 - Hiển thị tất cả ghi chúc");
                Console.WriteLine("3 - Tìm kiếm ghi chú");
                Console.WriteLine("4 - Xóa ghi chú");
                Console.WriteLine("5 - Lưu và thoát");
                Console.WriteLine("----------------------------");
            }

            static void AddNote()
            {
                Console.Clear();
                Console.WriteLine("--Thêm ghi chú mới--");
                Console.WriteLine("Nhập nội dung ghi chú (Nhập 'exit' để quay trở lại: ");
                Console.WriteLine("----------------------------");

                string Note = Console.ReadLine();

                if (Note.ToLower() == "exit")
                    return;

                if (!string.IsNullOrWhiteSpace(Note))
                {
                    string NoteFull = $"[{DateTime.Now:dd/MM/yyyy HH:mm}] {Note}";
                    ListNote.Add(NoteFull);
                    Console.WriteLine($"\nĐã thêm ghi chú thành công! (Tổng: {ListNote.Count} ghi chú.)");
                }
                else
                {
                    Console.WriteLine("\nGhi chú không được để trống!");
                }
            }

            static void ShowAllNote()
            {
                Console.Clear();
                Console.WriteLine("--Danh sách ghi chú--");

                if (ListNote.Count == 0)
                {
                    Console.WriteLine("Chưa có ghi chú nào :(( ");
                    return;
                }

                for (int i = 0; i < ListNote.Count; i++)
                {
                    Console.WriteLine($"    + {i + 1}. {ListNote[i]}");
                }

                Console.WriteLine($"\nTổng cộng: {ListNote.Count} ghi chú.");
            }

            static void FindNote()
            {
                Console.Clear();
                Console.WriteLine("--Tìm kiếm ghi chú--");

                if (ListNote.Count == 0)
                {
                    Console.WriteLine("Chưa có ghi chú nào được tìm kiếm :(( ");
                    return;
                }

                Console.WriteLine("Nhập từ khóa tìm kiếm: ");
                string KeyWork = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(KeyWork))
                {
                    Console.WriteLine("Từ khóa tìm kiếm không được để trống.");
                    return;
                }

                Console.WriteLine($"- Kết quả timf kiếm cho '{KeyWork}': ");
                Console.WriteLine("---------------------------------------");

                bool Finded = false;

                for (int i = 0; i < ListNote.Count; i++)
                {
                    if (ListNote[i].IndexOf(KeyWork, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        Console.WriteLine($"    + {i + 1}. {ListNote[i]}");
                        Finded = true;
                    }
                }

                if (!Finded)
                {
                    Console.WriteLine($"Không tim thấy ghi chú nào phù hợp '{KeyWork}'.");
                }
            }

            public static void SaveData()
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(NameFile))
                    {
                        foreach (string Note in ListNote)
                        {
                            writer.WriteLine(Note);
                        }
                    }

                    Console.WriteLine($"Đã lưu {ListNote.Count} ghi chú vào File '{NameFile}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: Lỗi khi lưu File: {ex.Message}");
                }
            }

            static void DownloadDataFile()
            {
                ListNote.Clear();

                try
                {
                    if (File.Exists(NameFile))
                    {
                        using (StreamReader reader = new StreamReader(NameFile))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                if (!string.IsNullOrWhiteSpace(line))
                                {
                                    ListNote.Add(line);
                                }
                            }
                        }

                        Console.WriteLine($"Đã tải {ListNote.Count} ghi chú từ File '{NameFile}'.");
                    }
                    else
                    {
                        Console.WriteLine("File ghi chú chưa tồn tại. Sẽ tạo File mới khi lưu.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: Lỗi khi đọc File: {ex.Message}");
                }
            }

            static void ClearNote()
            {
                Console.Clear();
                Console.WriteLine("--Xóa ghi chú--");

                if (ListNote.Count == 0)
                {
                    Console.WriteLine("Chưa có ghi chú nào để xóa :(( ");
                    return;
                }

                ShowAllNote();

                Console.WriteLine("\n- Nhập số thứ tự ghi chú cần xóa (0 để hủy): ");

                if (int.TryParse(Console.ReadLine(), out int STT) && STT >= 1 && STT <= ListNote.Count)
                {
                    string NoteIsClear = ListNote[STT - 1];
                    ListNote.RemoveAt(STT - 1);
                    Console.WriteLine($"Đã xóa ghi chú: {NoteIsClear}");
                }
                else if (STT != 0)
                {
                    Console.WriteLine("Số thứ tự không hợp lệ.");
                }
            }
        } 

        class NoteExtend
        {
            public string Title { get; set; }
            public string Content { get; set; }
            public string Type { get; set; }
            public DateTime DateCreat { get; set; }

            static List<NoteExtend> ListNoteExtend = new List<NoteExtend>();

            public static void NoteImprove()
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter("Note_Improve.txt"))
                    {
                        foreach (NoteExtend note in ListNoteExtend)
                        {
                            writer.WriteLine($"{note.Title} | {note.Content} | {note.Type} | {note.DateCreat:yyyy-MM-dd HH:mm:ss}");
                        }
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: {ex.Message}");
                }
            }
        }

        static void Main(string[] args)
        {
            ProgramNote.Running();
        }
    }
} 