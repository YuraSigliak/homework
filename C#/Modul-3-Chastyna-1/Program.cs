using System;
using System.Collections.Generic;
using System.Linq;

// Завдання 1
static void ShowSquare(int side, char symbol)
{
    for (int i = 0; i < side; i++)
    {
        for (int j = 0; j < side; j++)
            Console.Write(symbol);
        Console.WriteLine();
    }
}

// Завдання 2
static bool IsPalindrome(long number)
{
    if (number < 0)
        return false;

    string text = number.ToString();
    char[] chars = text.ToCharArray();
    Array.Reverse(chars);

    return text == new string(chars);
}

// Завдання 3
static int[] FilterArray(int[] original, int[] filter)
{
    List<int> result = new List<int>();

    foreach (int number in original)
    {
        if (!filter.Contains(number))
            result.Add(number);
    }

    return result.ToArray();
}

static int ReadInt(string message)
{
    Console.Write(message);
    return int.Parse(Console.ReadLine()!);
}

static string ReadText(string message)
{
    Console.Write(message);
    return Console.ReadLine() ?? "";
}

int choice;

do
{
    Console.WriteLine("\n--- МОДУЛЬ 3. ЧАСТИНА 1 ---");
    Console.WriteLine("1. Вивести квадрат");
    Console.WriteLine("2. Перевірити число на паліндром");
    Console.WriteLine("3. Фільтрація масиву");
    Console.WriteLine("4. Клас Веб-сайт");
    Console.WriteLine("5. Клас Журнал");
    Console.WriteLine("6. Клас Магазин");
    Console.WriteLine("7. Клас Резервуар");
    Console.WriteLine("0. Вихід");

    try
    {
        choice = ReadInt("Ваш вибір: ");

        switch (choice)
        {
            case 1:
                int side = ReadInt("Введіть довжину сторони: ");
                char symbol = ReadText("Введіть символ: ")[0];
                if (side > 0)
                    ShowSquare(side, symbol);
                else
                    Console.WriteLine("Довжина має бути більшою за нуль.");
                break;

            case 2:
                long number = long.Parse(ReadText("Введіть число: "));
                Console.WriteLine(IsPalindrome(number) ? "Це паліндром." : "Це не паліндром.");
                break;

            case 3:
                Console.WriteLine("Введіть елементи оригінального масиву через пробіл:");
                int[] original = Array.ConvertAll(ReadText("").Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
                Console.WriteLine("Введіть елементи масиву для фільтрації через пробіл:");
                int[] filter = Array.ConvertAll(ReadText("").Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
                int[] result = FilterArray(original, filter);
                Console.WriteLine("Результат: " + string.Join(" ", result));
                break;

            case 4:
                Website website = new Website();
                website.Input();
                website.Show();
                Console.WriteLine("Назва сайту: " + website.GetName());
                break;

            case 5:
                Magazine magazine = new Magazine();
                magazine.Input();
                magazine.Show();
                Console.WriteLine("Назва журналу: " + magazine.GetName());
                break;

            case 6:
                Shop shop = new Shop();
                shop.Input();
                shop.Show();
                Console.WriteLine("Назва магазину: " + shop.GetName());
                break;

            case 7:
                Console.WriteLine("Створення резервуара:");
                Console.WriteLine("1. Тільки об'єм");
                Console.WriteLine("2. Об'єм і матеріал");
                Console.WriteLine("3. Об'єм, матеріал і стан");
                int type = ReadInt("Ваш вибір: ");
                double capacity = double.Parse(ReadText("Введіть об'єм резервуара: "));
                Reservoir reservoir;

                if (type == 1)
                    reservoir = new Reservoir(capacity);
                else if (type == 2)
                    reservoir = new Reservoir(capacity, ReadText("Введіть матеріал: "));
                else if (type == 3)
                {
                    string material = ReadText("Введіть матеріал: ");
                    bool filled = ReadInt("Стан (1 - заповнений, 0 - порожній): ") == 1;
                    reservoir = new Reservoir(capacity, material, filled);
                }
                else
                {
                    Console.WriteLine("Неправильний вибір.");
                    break;
                }

                int action;
                do
                {
                    reservoir.Show();
                    Console.WriteLine("1. Заповнити резервуар");
                    Console.WriteLine("2. Спустошити резервуар");
                    Console.WriteLine("0. Назад");
                    action = ReadInt("Ваш вибір: ");

                    if (action == 1)
                    {
                        double amount = double.Parse(ReadText("На скільки літрів заповнити: "));
                        reservoir.Fill(amount);
                    }
                    else if (action == 2)
                    {
                        double amount = double.Parse(ReadText("На скільки літрів спустошити: "));
                        reservoir.Empty(amount);
                    }
                } while (action != 0);
                break;

            case 0:
                Console.WriteLine("Завершення програми.");
                break;

            default:
                Console.WriteLine("Неправильний пункт меню.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Помилка: введіть коректне число або значення.");
        choice = -1;
    }
    catch (Exception ex)
    {
        Console.WriteLine("Помилка: " + ex.Message);
        choice = -1;
    }

} while (choice != 0);

// Клас Веб-сайт
class Website
{
    private string name = "";
    private string path = "";
    private string description = "";
    private string ip = "";

    public void Input()
    {
        Console.Write("Назва сайту: ");
        name = Console.ReadLine() ?? "";
        Console.Write("Шлях до сайту: ");
        path = Console.ReadLine() ?? "";
        Console.Write("Опис сайту: ");
        description = Console.ReadLine() ?? "";
        Console.Write("IP-адреса: ");
        ip = Console.ReadLine() ?? "";
    }

    public void Show()
    {
        Console.WriteLine("\nІнформація про сайт:");
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Шлях: " + path);
        Console.WriteLine("Опис: " + description);
        Console.WriteLine("IP: " + ip);
    }

    public string GetName() => name;
    public void SetName(string value) => name = value;
    public string GetPath() => path;
    public void SetPath(string value) => path = value;
    public string GetDescription() => description;
    public void SetDescription(string value) => description = value;
    public string GetIp() => ip;
    public void SetIp(string value) => ip = value;
}

// Клас Журнал
class Magazine
{
    private string name = "";
    private int year;
    private string description = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        Console.Write("Назва журналу: ");
        name = Console.ReadLine() ?? "";
        Console.Write("Рік заснування: ");
        year = int.Parse(Console.ReadLine()!);
        Console.Write("Опис журналу: ");
        description = Console.ReadLine() ?? "";
        Console.Write("Контактний телефон: ");
        phone = Console.ReadLine() ?? "";
        Console.Write("Контактний email: ");
        email = Console.ReadLine() ?? "";
    }

    public void Show()
    {
        Console.WriteLine("\nІнформація про журнал:");
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Рік заснування: " + year);
        Console.WriteLine("Опис: " + description);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("Email: " + email);
    }

    public string GetName() => name;
    public void SetName(string value) => name = value;
    public int GetYear() => year;
    public void SetYear(int value) => year = value;
    public string GetDescription() => description;
    public void SetDescription(string value) => description = value;
    public string GetPhone() => phone;
    public void SetPhone(string value) => phone = value;
    public string GetEmail() => email;
    public void SetEmail(string value) => email = value;
}

// Клас Магазин
class Shop
{
    private string name = "";
    private string address = "";
    private string profile = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        Console.Write("Назва магазину: ");
        name = Console.ReadLine() ?? "";
        Console.Write("Адреса: ");
        address = Console.ReadLine() ?? "";
        Console.Write("Опис профілю магазину: ");
        profile = Console.ReadLine() ?? "";
        Console.Write("Контактний телефон: ");
        phone = Console.ReadLine() ?? "";
        Console.Write("Контактний email: ");
        email = Console.ReadLine() ?? "";
    }

    public void Show()
    {
        Console.WriteLine("\nІнформація про магазин:");
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Адреса: " + address);
        Console.WriteLine("Профіль: " + profile);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("Email: " + email);
    }

    public string GetName() => name;
    public void SetName(string value) => name = value;
    public string GetAddress() => address;
    public void SetAddress(string value) => address = value;
    public string GetProfile() => profile;
    public void SetProfile(string value) => profile = value;
    public string GetPhone() => phone;
    public void SetPhone(string value) => phone = value;
    public string GetEmail() => email;
    public void SetEmail(string value) => email = value;
}

// Клас Резервуар
class Reservoir
{
    private double capacity;
    private double currentVolume;
    private string material;

    public Reservoir(double capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Об'єм має бути більшим за нуль.");

        this.capacity = capacity;
        material = "Не вказано";
        currentVolume = 0;
    }

    public Reservoir(double capacity, string material) : this(capacity)
    {
        this.material = material;
    }

    public Reservoir(double capacity, string material, bool filled) : this(capacity, material)
    {
        currentVolume = filled ? capacity : 0;
    }

    public void Fill(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Кількість має бути більшою за нуль.");
            return;
        }

        if (currentVolume + amount > capacity)
        {
            Console.WriteLine("Помилка: резервуар буде переповнений!");
            return;
        }

        currentVolume += amount;
        Console.WriteLine("Резервуар заповнено.");
    }

    public void Empty(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Кількість має бути більшою за нуль.");
            return;
        }

        if (amount > currentVolume)
        {
            Console.WriteLine("У резервуарі недостатньо рідини.");
            return;
        }

        currentVolume -= amount;
        Console.WriteLine("Рідину злито.");
    }

    public void Show()
    {
        Console.WriteLine("\nМатеріал: " + material);
        Console.WriteLine("Об'єм: " + currentVolume + " / " + capacity);
    }
}
