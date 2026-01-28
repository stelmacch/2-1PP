using System;
using System.IO;
using Lab5Lib;

namespace Lab5Test
{
    internal class Program
    {
        static void Main(string[] args)
         {
            // ---------- УСПЕШНО ----------

            {
                IWriter writer = new StrWriter();
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecSHA512(rsa);

                string? result = hash.Save("AAAABBBBCCCC");
                bool testresult = testSHA512_SA(result, Constant.Delimiter);

                Console.WriteLine($"тест 1 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new FileWriter(@"D:\test2.txt");
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecSHA512(rsa);

                string? result = hash.Save("BBBBCCCC");

                using StreamReader reader = new StreamReader(result!);
                string? message = reader.ReadLine();
                  
                bool testresult = testSHA512_SA(message, Constant.Delimiter);
                Console.WriteLine($"тест 2 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecMD5(rsa);

                string? result = hash.Save("AAAAACCCCBBBB");
                bool testresult = testMD5_SA(result, Constant.Delimiter);

                Console.WriteLine($"тест 3 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new FileWriter(@"D:\test4.txt");
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecMD5(rsa);

                string? result = hash.Save("AAAABBBBCCCCDDDD");

                using StreamReader reader = new StreamReader(result!);
                string? message = reader.ReadLine();

                bool testresult = testMD5_SA(message, Constant.Delimiter);
                Console.WriteLine($"тест 4 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter hash = new DecSHA512(writer);

                string? result = hash.Save("AAAAAEEEEEBBBBCCCC");
                bool testresult = testSHA512(result, Constant.Delimiter);

                Console.WriteLine($"тест 5 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter hash = new DecMD5(writer);

                string? result = hash.Save("AAAAABBBBCCCCHHHH");
                bool testresult = testMD5(result, Constant.Delimiter);

                Console.WriteLine($"тест 6 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new FileWriter();
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecSHA512(rsa);

                string? result = hash.Save("AAAABBBBCCCCDDDD");

                using StreamReader reader = new StreamReader(result!);
                string? message = reader.ReadLine();

                bool testresult = testSHA512_SA(message, Constant.Delimiter);
                Console.WriteLine($"тест 7 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            // ---------- НЕ УСПЕШНО ----------

            {
                IWriter writer = new StrWriter();
                IWriter hash = new DecSHA512(writer);

                string? result = hash.Save("AAAABBBBCCCC");
                bool testresult = testMD5(result, Constant.Delimiter);

                Console.WriteLine($"тест 8 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter hash = new DecSHA512(writer);

                string? result = hash.Save($"AAAAA{Constant.Delimiter}BBBBCCCC");
                bool testresult = testSHA512(result, Constant.Delimiter);

                Console.WriteLine($"тест 9 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter hash = new DecMD5(writer);

                string? result = hash.Save($"AAAAA{Constant.Delimiter}BBBBCCCC");
                bool testresult = testSHA512(result, Constant.Delimiter);

                Console.WriteLine($"тест 10 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new StrWriter();
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecMD5(rsa);

                string? result = hash.Save("HHHAAAAABBBBCCCC");
                bool testresult = testSHA512_SA(result, Constant.Delimiter);

                Console.WriteLine($"тест 11 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new FileWriter(@"D:\test12.txt");
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecSHA512(rsa);

                string? result = hash.Save("BBBBCCCC");

                using StreamReader reader = new StreamReader(result!);
                string? message = reader.ReadLine();

                bool testresult = testSHA512_SA("BBBBXCCCC", Constant.Delimiter);
                Console.WriteLine($"тест 12 - {(testresult ? "успешно" : "НЕ успешно")}");
            }

            {
                IWriter writer = new FileWriter(@"D:\test13.txt");
                IWriter rsa = new DecRSA(writer);
                IWriter hash = new DecMD5(rsa);

                string? result = hash.Save("BBBBCCCC");

                using StreamReader reader = new StreamReader(result!);
                string? message = reader.ReadLine();

                bool testresult = testSHA512_SA(message, Constant.Delimiter);
                Console.WriteLine($"тест 13 - {(testresult ? "успешно" : "НЕ успешно")}");
            }
        }

        // ---------------- ПРОВЕРКИ ----------------

        static bool testSHA512(string? message, char delimiter)
        {
            if (message == null) return false;
            int k = message.LastIndexOf(delimiter);
            if (k < 0) return false;

            string text = message[..k];
            string hash = message[(k + 1)..];

            using var sha = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var calc = Convert.ToBase64String(sha.ComputeHash(bytes));

            return calc == hash;
        }

        static bool testMD5(string? message, char delimiter)
        {
            if (message == null) return false;
            int k = message.LastIndexOf(delimiter);
            if (k < 0) return false;

            string text = message[..k];
            string hash = message[(k + 1)..];

            using var md5 = System.Security.Cryptography.MD5.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var calc = Convert.ToBase64String(md5.ComputeHash(bytes));

            return calc == hash;
        }

        static bool testSHA512_SA(string? message, char delimiter)
        {
            if (message == null) return false;
            string[] parts = message.Split(delimiter);
            if (parts.Length < 3) return false;

            string text = parts[0];
            string hash = parts[1];

            using var sha = System.Security.Cryptography.SHA512.Create();//хешируем
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);//переводим текст в байты
            var calc = Convert.ToBase64String(sha.ComputeHash(bytes));

            return calc == hash;
        }

        static bool testMD5_SA(string? message, char delimiter)
        {
            if (message == null) return false;
            string[] parts = message.Split(delimiter);
            if (parts.Length < 3) return false;

            string text = parts[0];
            string hash = parts[1];

            using var md5 = System.Security.Cryptography.MD5.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var calc = Convert.ToBase64String(md5.ComputeHash(bytes));

            return calc == hash;
        }
    }
}
