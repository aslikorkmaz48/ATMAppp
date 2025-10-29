using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static Dictionary<string, int> users = new Dictionary<string, int>()
    {
        {"alice", 1000},
        {"bob", 500},
        {"charlie", 1200}
    };

    static string logFolder = "Logs";

    static void Main()
    {
        if (!Directory.Exists(logFolder))
            Directory.CreateDirectory(logFolder);

        Console.WriteLine("ATM Uygulamasına Hoşgeldiniz!");
        string username = "";
        while (true)
        {
            Console.Write("Kullanıcı adınızı girin: ");
            username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Kullanıcı adı boş olamaz.");
                continue;
            }

            if (!users.ContainsKey(username))
            {
                Console.WriteLine("Kullanıcı bulunamadı. Yeni kullanıcı olarak kaydolmak ister misiniz? (E/H)");
                string answer = Console.ReadLine().ToUpper();
                if (answer == "E")
                {
                    users[username] = 0; // Yeni kullanıcı bakiyesi 0 ile başlar
                    Console.WriteLine($"{username} kaydedildi, bakiyeniz 0 TL.");
                    break;
                }
                else
                {
                    Console.WriteLine("Lütfen geçerli kullanıcı adı girin.");
                    continue;
                }
            }
            else
            {
                Console.WriteLine($"{username} kullanıcı adıyla giriş yapıldı. Mevcut bakiyeniz: {users[username]} TL");
                break;
            }
        }

        int attempts = 0;
        bool exit = false;
        List<string> transactionLog = new List<string>();

        while (!exit)
        {
            Console.WriteLine("\nYapmak istediğiniz işlemi seçin:");
            Console.WriteLine("1. Para Çekme");
            Console.WriteLine("2. Para Yatırma");
            Console.WriteLine("3. Ödeme Yapma");
            Console.WriteLine("4. Hesap Bakiyesi Görüntüle");
            Console.WriteLine("5. Gün Sonu (EOD)");
            Console.WriteLine("6. Çıkış");

            Console.Write("Seçiminiz: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Çekmek istediğiniz miktarı girin: ");
                    if (int.TryParse(Console.ReadLine(), out int withdrawAmount))
                    {
                        if (withdrawAmount <= users[username])
                        {
                            users[username] -= withdrawAmount;
                            Console.WriteLine($"{withdrawAmount} TL çekildi.");
                            transactionLog.Add($"{DateTime.Now}: {username} para çekti: {withdrawAmount} TL");
                        }
                        else
                        {
                            Console.WriteLine("Yetersiz bakiye!");
                            transactionLog.Add($"{DateTime.Now}: {username} başarısız para çekme denemesi: {withdrawAmount} TL");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz miktar!");
                    }
                    break;

                case "2":
                    Console.Write("Yatırmak istediğiniz miktarı girin: ");
                    if (int.TryParse(Console.ReadLine(), out int depositAmount))
                    {
                        users[username] += depositAmount;
                        Console.WriteLine($"{depositAmount} TL yatırıldı.");
                        transactionLog.Add($"{DateTime.Now}: {username} para yatırdı: {depositAmount} TL");
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz miktar!");
                    }
                    break;

                case "3":
                    Console.Write("Ödemek istediğiniz miktarı girin: ");
                    if (int.TryParse(Console.ReadLine(), out int payment))
                    {
                        if (payment <= users[username])
                        {
                            users[username] -= payment;
                            Console.WriteLine($"{payment} TL ödendi.");
                            transactionLog.Add($"{DateTime.Now}: {username} ödeme yaptı: {payment} TL");
                        }
                        else
                        {
                            Console.WriteLine("Yetersiz bakiye!");
                            transactionLog.Add($"{DateTime.Now}: {username} başarısız ödeme denemesi: {payment} TL");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz miktar!");
                    }
                    break;

                case "4":
                    Console.WriteLine($"Mevcut bakiye: {users[username]} TL");
                    break;

                case "5":
                    string fileName = $"EOD_{DateTime.Now:ddMMyyyy}.txt";
                    string filePath = Path.Combine(logFolder, fileName);
                    File.WriteAllLines(filePath, transactionLog);
                    Console.WriteLine($"Gün sonu raporu oluşturuldu: {filePath}");
                    break;

                case "6":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim!");
                    attempts++;
                    if (attempts >= 3)
                    {
                        Console.WriteLine("Çok sayıda hatalı giriş denemesi! Sistemden çıkılıyor.");
                        transactionLog.Add($"{DateTime.Now}: {username} çok sayıda hatalı giriş denemesi.");
                        exit = true;
                    }
                    break;
            }
        }

        Console.WriteLine("ATM uygulamasından çıkılıyor. İyi günler!");
    }
}
