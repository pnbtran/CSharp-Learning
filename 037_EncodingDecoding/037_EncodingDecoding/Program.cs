using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _037_EncodingDecoding
{
    internal class Program
    {
        // CLASS MA HOA CAESAR 
        public class CaesarCipher
        {
            // PHUONG THUC CHUAN HOA SHIFT - tranh loi khi gap gia tri am
            private static int NormalizeShift (int shift)
            {
                return ((shift % 26) + 26) % 26;
            }

            public static string Encrypt (string plainText, int shift)
            {
                char[] result = new char[plainText.Length];

                for (int i = 0; i < plainText.Length; i++)
                {
                    char ch = plainText[i]; 

                    // Chi cho phep ma hoa ki tu chu
                    if (char.IsLetter(ch))
                    {
                        char offset = char.IsUpper(ch) ? 'A' : 'a';

                        // Goi - chuan hoa shift  
                        shift = NormalizeShift(shift);

                        result[i] = (char)(((ch + shift - offset) % 26) + offset); 
                    }
                    else
                    {
                        // Ki tu khong phai chu cai - khong doi 
                        result[i] = ch; 
                    }
                }
                return new string(result); 
            }

            //PHUONG THUC GIAI MA CAESAR 
            public static string Decrypt (string cipherText, int shift)
            {
                shift = NormalizeShift (shift);

                // Giai bang cach dich chuyen nguoc 
                return Encrypt (cipherText, 26 - shift); 
            }
        }

        // CLASS MA HOA DAO NGUOC 
        public class ReverseCipher
        {
            public static string Encrypt (string plainText1)
            {
                char[] charArray = plainText1.ToCharArray();
                Array.Reverse(charArray);
                return new string(charArray);
            }

            public static string Decrypt (string cipherText1)
            {
                return Encrypt (cipherText1);
            }
        }

        // KET HOP NHIEU PHUONG PHAP (dao nguoc truoc - Caesar sau)
        public class CombinedCipher
        {
            public static string Encrypt (string plainText2, int shift2)
            {
                string reverse = ReverseCipher.Encrypt (plainText2);

                string final = CaesarCipher.Encrypt (reverse, shift2);

                return final; 
            }

            public static string Decrypt (string cipherText2, int shift2)
            {
                string caesarDecrypted = CaesarCipher.Decrypt (cipherText2, shift2);

                string final = ReverseCipher.Decrypt (caesarDecrypted);

                return final;
            }
        }

        /*
        // KIEM TRA DU LIEU DAU VAO 
        public class ValidationHelper
        {
            public static bool IsValidInput(string input)
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("LOI: Chuoi khong duoc de trong!");

                    return false; 
                }

                if (input.Length > 1000)
                {
                    Console.WriteLine("CANH BAO: Chuoi qua dai, co the gay giam hieu suat!");

                    return false; 
                }
                return true; 
            }
        }
        */

        // BANG THAY THE SUBSTITUTION) 
        public class CustomSubstitutionCipher
        {
            private static string originalChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            private static string substituteChars = "ZYXWVUTSRQPONMLKJIHGFEDCBAzyxwvutsrqponmlkjihgfedcba";

            public static string Encrypt(String plainText3)
            {
                char[] result3 = new char[plainText3.Length];

                for (int i = 0; i < plainText3.Length; i++)
                {
                    char ch = plainText3[i];

                    int index = originalChars.IndexOf(ch);

                    if (index >= 0)
                    {
                        result3[i] = substituteChars[index];
                    }
                    else
                    {
                        result3[i] = ch;
                    }
                }
                return new string(result3);
            }

            public static string Decrypt (string cipherText3)
            {
                char[] result3 = new char[cipherText3.Length];

                for (int i = 0; i < cipherText3.Length; i++)
                {
                    char ch = cipherText3[i];

                    int index = substituteChars.IndexOf(ch); 

                    if (index >= 0)
                    {
                        result3[i] = originalChars[index];
                    }
                    else
                    {
                        result3[i] = ch;
                    }
                }
                return new string(result3);
            }

        }

        // THEM MENU TUONG TAC
        class Interactive
        {
            public static void  Running()
            {
                bool continueRunning = true;

                while (continueRunning)
                {
                    Console.Clear();
                    Console.WriteLine("CHUONG TRINH MA HOA CO BAN");
                    Console.WriteLine("1 - Ma hoa Caesar");
                    Console.WriteLine("2 - Ma hoa dao nguoc");
                    Console.WriteLine("3 - Ma hoa ket hop");
                    Console.WriteLine("4 - Ma hoa bang bang thay the");
                    Console.WriteLine("5 - Thoat chuong trinh");
                    Console.Write("\nChon chu nang (1-5): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            RunCaesarCipher();
                            break;

                        case "2":
                            RunReverseCipher();
                            break;


                        case "3":
                            RunCombinedCipher();
                            break;

                        case "4":
                            RunCustomSubstitutionCipher();
                            break;

                        case "5":
                            continueRunning = false;
                            Console.WriteLine("\nCam on da su dung chuong trinh!");
                            break;
                        default:
                            Console.WriteLine("Lua chon khong hop le.");
                            break; 
                    }
                }
            }

            static void CheckResult(string original, string decrypted)
            {
                if (original == decrypted)
                {
                    Console.WriteLine("\n- Kiem tra: MA HOA/GIAI MA THANH CONG!");
                }
                else
                {
                    Console.WriteLine("\n- Kiem tra: LOI! Ket qua khong trung khop!");
                }
            }

            static void RunCaesarCipher()
            {
                Console.Write("\nNhap chuoi can ma hoa: "); 
                string input = Console.ReadLine();

                Console.Write("Nhap so can dich chuyen: ");
                int shift;

                while (!int.TryParse(Console.ReadLine(), out shift))
                {
                    Console.Write("Vui long nhap lai mot so nguyen: ");
                }

                string endcryptCaesar = CaesarCipher.Encrypt (input, shift); 
                Console.WriteLine($"- Ket qua ma hoa: {endcryptCaesar}");

                string decryptCaesar = CaesarCipher.Decrypt(endcryptCaesar, shift);
                Console.WriteLine($"- Ket qua giai ma: {decryptCaesar}");

                CheckResult(input, decryptCaesar); 

                Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
                Console.ReadKey();
            }

            static void RunReverseCipher()
            {
                Console.Write("\nNhap chuoi can ma hoa: ");
                string input = Console.ReadLine();

                string endcryptReverseCipher = ReverseCipher.Encrypt(input);
                Console.WriteLine($"- Ket qua ma hoa: {endcryptReverseCipher}");

                string decryptReverseCipher = ReverseCipher.Decrypt(endcryptReverseCipher);
                Console.WriteLine($"- Ket qua giai ma: {decryptReverseCipher}");

                CheckResult(input, decryptReverseCipher);

                Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
                Console.ReadKey();
            }

            static void RunCombinedCipher()
            {
                Console.Write("\nNhap chuoi can ma hoa: ");
                string input = Console.ReadLine();

                Console.Write("Nhap so can dich chuyen: ");
                int shift;

                while (!int.TryParse(Console.ReadLine(), out shift))
                {
                    Console.Write("Vui long nhap lai mot so nguyen: ");
                }

                string endcryptCombinedCipher = CombinedCipher.Encrypt(input, shift);
                Console.WriteLine($"- Ket qua ma hoa: {endcryptCombinedCipher}");

                string decryptCombinedCipher = CombinedCipher.Decrypt(endcryptCombinedCipher, shift);
                Console.WriteLine($"- Ket qua giai ma: {decryptCombinedCipher}");

                CheckResult(input, decryptCombinedCipher);

                Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
                Console.ReadKey();
            }

            static void RunCustomSubstitutionCipher()
            {
                Console.Write("\nNhap chuoi can ma hoa: ");
                string input = Console.ReadLine();

                string endcryptCustomSubstitutionCipher = CustomSubstitutionCipher.Encrypt(input);
                Console.WriteLine($"- Ket qua ma hoa: {endcryptCustomSubstitutionCipher}");

                string decryptCustomSubstitutionCipher = CustomSubstitutionCipher.Decrypt(endcryptCustomSubstitutionCipher);
                Console.WriteLine($"- Ket qua giai ma: {decryptCustomSubstitutionCipher}");

                CheckResult(input, decryptCustomSubstitutionCipher);

                Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
                Console.ReadKey();
            }
        }

        static void Main(string[] args)
        {
            Interactive.Running();


            /*
            // MA HOA CAESAR 
            Console.WriteLine("CHUONG TRINH MA HOA CAESAR");

            Console.Write("Nhap chuoi can ma hoa: ");
            string input = Console.ReadLine();

            ValidationHelper.IsValidInput(input);

            Console.Write("Nhap so can dich chuyen: ");
            int shift;

            while (!int.TryParse(Console.ReadLine(), out shift))
            {
                Console.Write("Vui long nhap lai mot so nguyen: ");
            }

            string encrypted = CaesarCipher.Encrypt(input, shift);
            Console.WriteLine($"\n- Chuoi da ma hoa: {encrypted}");

            string decrypted = CaesarCipher.Decrypt(encrypted, shift);
            Console.WriteLine($"\n- Chuoi da giai ma: {decrypted}");

            // Kiem tra ket qua 
            if (input == decrypted)
            {
                Console.WriteLine("\n- Da ma hoa thanh cong!");
            }
            else
            {
                Console.WriteLine("\n- Co loi xay ra trong qua trinh xu li!");
            }

            //--------------------------------------------------------------------
            // MA HOA DAO NGUOC
            Console.WriteLine("Phuong thuc - Ma hoa dao nguoc");

            string cipherText1 = ReverseCipher.Encrypt(input);
            Console.WriteLine($"\n- Van ban duoc ma hoa: {cipherText1}");

            string decryptedText1 = ReverseCipher.Decrypt(cipherText1);
            Console.WriteLine($"\n- Van ban duoc giai ma: {decryptedText1}");

            //--------------------------------------------------------------------
            // kET HOP NHIEU PHUONG PHAP 
            Console.WriteLine("Phuong thuc - Ma hoa ket hop");

            string encrypted2 = CombinedCipher.Encrypt(input, shift);
            Console.WriteLine($"\n- Chuoi da ma hoa: {encrypted2}");

            string decrypted2 = CombinedCipher.Decrypt(encrypted2, shift);
            Console.WriteLine($"\n- Chuoi da giai ma: {decrypted2}");


            //--------------------------------------------------------------------
            // BANG THAY THE TUY CHINH
            Console.WriteLine("Phuong thuc - Substitution");

            string encrypted3 = CustomSubstitutionCipher.Encrypt(input);
            Console.WriteLine($"\n- Chuoi da ma hoa: {encrypted3}");

            string decrypted3 = CustomSubstitutionCipher.Decrypt(encrypted3);
            Console.WriteLine($"\n- Chuoi da giai ma: {decrypted3}");
            */
        }
    }
}
