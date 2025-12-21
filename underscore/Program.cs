using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Lab5
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }

    public static class IdGenerator
    {
        public static int GenerateNewId(string path)
        {
            if (!File.Exists(path)) return 1;
            var lines = File.ReadAllLines(path).Skip(1);
            int max = 0;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (int.TryParse(parts[0], out int id))
                {
                    if (id > max) max = id;
                }
            }
            return max + 1;
        }
    }

    public class ProductRepository
    {
        private const string FilePath = "products.csv";
        private const string Header = "Id,Назва,Ціна,Кількість";

        public ProductRepository()
        {
            if (!File.Exists(FilePath))
            {
                File.WriteAllLines(FilePath, new[] { Header }, Encoding.UTF8);
            }
        }

        public List<Product> GetAll()
        {
            var products = new List<Product>();
            if (!File.Exists(FilePath)) return products;

            var lines = File.ReadAllLines(FilePath, Encoding.UTF8);
            if (lines.Length <= 1 || lines[0] != Header) return products;

            foreach (var line in lines.Skip(1))
            {
                try
                {
                    var parts = line.Split(',');
                    if (parts.Length != 4) continue;

                    products.Add(new Product
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Price = decimal.Parse(parts[2]),
                        Quantity = int.Parse(parts[3])
                    });
                }
                catch { continue; }
            }
            return products;
        }

        public void Add(string name, decimal price, int quantity)
        {
            int id = IdGenerator.GenerateNewId(FilePath);
            string line = $"{id},{name},{price},{quantity}";
            File.AppendAllLines(FilePath, new[] { line }, Encoding.UTF8);
        }

        public void Update(int id, string name, decimal price, int quantity)
        {
            var products = GetAll();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Name = name;
                product.Price = price;
                product.Quantity = quantity;
                SaveAll(products);
            }
        }

        public void Delete(int id)
        {
            var products = GetAll().Where(p => p.Id != id).ToList();
            SaveAll(products);
        }

        private void SaveAll(List<Product> products)
        {
            var lines = new List<string> { Header };
            lines.AddRange(products.Select(p => $"{p.Id},{p.Name},{p.Price},{p.Quantity}"));
            File.WriteAllLines(FilePath, lines, Encoding.UTF8);
        }
    }

    public class AuthService
    {
        private const string UserFile = "users.csv";
        private const string Header = "Id,Email,PasswordHash";

        public AuthService()
        {
            if (!File.Exists(UserFile))
            {
                File.WriteAllLines(UserFile, new[] { Header }, Encoding.UTF8);
            }
        }

        public bool Register(string email, string password)
        {
            var users = LoadUsers();
            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase))) return false;

            int id = IdGenerator.GenerateNewId(UserFile);
            string hash = PasswordHasher.HashPassword(password);
            File.AppendAllLines(UserFile, new[] { $"{id},{email},{hash}" }, Encoding.UTF8);
            return true;
        }

        public bool Login(string email, string password)
        {
            string hash = PasswordHasher.HashPassword(password);
            return LoadUsers().Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hash);
        }

        private List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(UserFile)) return users;

            var lines = File.ReadAllLines(UserFile, Encoding.UTF8);
            foreach (var line in lines.Skip(1))
            {
                try
                {
                    var parts = line.Split(',');
                    if (parts.Length != 3) continue;
                    users.Add(new User { Id = int.Parse(parts[0]), Email = parts[1], PasswordHash = parts[2] });
                }
                catch { continue; }
            }
            return users;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            AuthService auth = new AuthService();
            ProductRepository repo = new ProductRepository();
            bool isRunning = true;
            bool isAuthenticated = false;

            while (isRunning)
            {
                if (!isAuthenticated)
                {
                    Console.WriteLine("\n1. Реєстрація\n2. Вхід\n0. Вихід");
                    Console.Write("Виберіть дію: ");
                    string choice = Console.ReadLine();
                    if (choice == "1")
                    {
                        Console.Write("Email: "); string e = Console.ReadLine();
                        Console.Write("Пароль: "); string p = Console.ReadLine();
                        if (auth.Register(e, p)) Console.WriteLine("Реєстрація успішна!");
                        else Console.WriteLine("Помилка: користувач з таким Email вже існує.");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Email: "); string e = Console.ReadLine();
                        Console.Write("Пароль: "); string p = Console.ReadLine();
                        isAuthenticated = auth.Login(e, p);
                        if (!isAuthenticated) Console.WriteLine("Невірний Email або пароль.");
                        else Console.WriteLine("Ви успішно увійшли в систему!");
                    }
                    else if (choice == "0") isRunning = false;
                }
                else
                {
                    Console.WriteLine("\n--- МЕНЮ ТОВАРІВ ---");
                    Console.WriteLine("1. Переглянути всі товари");
                    Console.WriteLine("2. Додати новий товар");
                    Console.WriteLine("3. Редагувати товар");
                    Console.WriteLine("4. Видалити товар");
                    Console.WriteLine("5. Статистика");
                    Console.WriteLine("6. Вийти з акаунту");
                    Console.Write("Дія: ");
                    string choice = Console.ReadLine();

                    try
                    {
                        switch (choice)
                        {
                            case "1":
                                var list = repo.GetAll();
                                Console.WriteLine($"\n| {"ID",-4} | {"Назва",-20} | {"Ціна",-10} | {"К-сть",-7} |");
                                Console.WriteLine(new string('-', 53));
                                foreach (var x in list) Console.WriteLine($"| {x.Id,-4} | {x.Name,-20} | {x.Price,-10} | {x.Quantity,-7} |");
                                break;
                            case "2":
                                Console.Write("Назва товару: "); string n = Console.ReadLine();
                                Console.Write("Ціна: "); decimal pr = decimal.Parse(Console.ReadLine());
                                Console.Write("Кількість: "); int q = int.Parse(Console.ReadLine());
                                repo.Add(n, pr, q);
                                Console.WriteLine("Товар додано.");
                                break;
                            case "3":
                                Console.Write("Введіть ID товару для редагування: "); int idU = int.Parse(Console.ReadLine());
                                Console.Write("Нова назва: "); string nU = Console.ReadLine();
                                Console.Write("Нова ціна: "); decimal prU = decimal.Parse(Console.ReadLine());
                                Console.Write("Нова кількість: "); int qU = int.Parse(Console.ReadLine());
                                repo.Update(idU, nU, prU, qU);
                                Console.WriteLine("Дані оновлено.");
                                break;
                            case "4":
                                Console.Write("Введіть ID для видалення: "); int idD = int.Parse(Console.ReadLine());
                                repo.Delete(idD);
                                Console.WriteLine("Товар видалено.");
                                break;
                            case "5":
                                var stats = repo.GetAll();
                                if (stats.Any())
                                {
                                    Console.WriteLine("\n--- СТАТИСТИКА ---");
                                    Console.WriteLine($"Загальна кількість найменувань: {stats.Count}");
                                    Console.WriteLine($"Середня ціна товару: {stats.Average(x => x.Price):F2} грн");
                                    Console.WriteLine($"Найдорожчий товар: {stats.Max(x => x.Price)} грн");
                                    Console.WriteLine($"Найбільша кількість (од.): {stats.Max(x => x.Quantity)}");
                                    Console.WriteLine($"Загальна вартість усіх товарів: {stats.Sum(x => x.Price * x.Quantity):F2} грн");
                                }
                                else Console.WriteLine("Дані для статистики відсутні.");
                                break;
                            case "6":
                                isAuthenticated = false;
                                Console.WriteLine("Вихід виконано.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Помилка: {ex.Message}. Перевірте коректність вводу.");
                    }
                }
            }
        }
    }
}