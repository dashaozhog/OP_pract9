//завдання 1. простий логер
//створіть програму, яка симулює логування подій. програма повинна в циклі просити
//користувача ввести повідомлення. кожне введене повідомлення має бути записане у файл
//app.log з нового рядка, з додаванням поточної дати та часу на початку. наприклад: [2025-10-08
//14:30:15] user logged in.. програма завершує роботу, коли користувач вводить слово exit.


using System;
using System.IO;
using System.Reflection;
using System.Reflection.PortableExecutable;
namespace Pract9;

//class Program
//{
//    static void Main(string[] args)
//    {
//        string path = "app.log";
//        File.AppendAllText(path, $"[{DateTime.Now}] User logged in \n");
//        Console.WriteLine("Enter log message(EXIT to exit)");
//        string message = Console.ReadLine();
//        File.AppendAllText(path, $"[{DateTime.Now}] {message} \n");
//        while (message != "EXIT")
//        {

//            message = Console.ReadLine();
//            File.AppendAllText(path, $"[{DateTime.Now}] {message} \n");
//        }
//        Console.WriteLine("Logging ended");
//    }
//}

//Завдання 2. Аналіз файлу даних
//Створіть вручну текстовий файл data.csv з таким вмістом:
//ProductName,Price,Quantity
//Laptop,35000,10
//Mouse,800,50
//Keyboard,1200,30
//Напишіть програму, яка:

//1. Читає цей файл по рядках (пропускаючи перший рядок-заголовок).
//2. Для кожного рядка розбиває його на частини по комі.
//3. Обчислює загальну вартість товарів на складі (сума всіх Price * Quantity).
//4. Записує у новий файл report.txt звіт із загальною вартістю.


//class Program
//{
//    static void Main(string[] args)
//    {
//        string path = "data.csv";
//        int overallPrice = 0;


//        using (StreamReader reader = new StreamReader(path))
//        {
//            string line;
//            int linenumber = 1;
//            while (true)
//            {
//                if (linenumber == 1)
//                {
//                    reader.ReadLine();
//                    linenumber += 1;
//                }
//                else
//                {
//                    while ((line = reader.ReadLine()) != null)
//                    {
//                        string[] parts = line.Split(",");
//                        Console.WriteLine(parts);
//                        overallPrice += int.Parse(parts[1]) * int.Parse(parts[2]);
//                    }
//                    break;
//                }
//            }

//        }
//        string writePath = "report.txt";
//        using (StreamWriter writer = new StreamWriter(writePath, false))
//        {
//            writer.WriteLine("All products price: " + overallPrice);
//        }
//        Console.WriteLine(overallPrice);
//    }
//}


//Завдання 3. Індивідуальне завдання

//Реалізувати просту телефонну книгу на файлах. Програма має дозволяти додавати новий
//контакт (Ім'я;Телефон) у файл та шукати телефон за ім'ям.

class PhoneBook
{
    public string Path { get; private set; }
    
    public PhoneBook(string path)
    {
        Path = path;
        createFile();
        
    }
    public PhoneBook()
    {
        Path = "data.txt";
        createFile();
    }

    private int lastIndex()
    {
        int index = 0;
        using (StreamReader sw = new StreamReader(Path)) {
            string line = sw.ReadLine();
            

            while (line != null) {
                line = sw.ReadLine();
                index += 1;
            } 
        }
        return index;    
    }

    public void createFile()
    {
        if (!File.Exists(Path) || new FileInfo(Path).Length == 0)
        {
            using (StreamWriter sw = new StreamWriter(Path))
            {
                sw.WriteLine("INDEX | NAME | NUMBER");
            }
        }

    }

    public void addContact(string name, string number)
    {
        int nextIndex = lastIndex(); 
        using (StreamWriter sw = new StreamWriter(Path, true))
        {
            sw.WriteLine($"{nextIndex} | {name} | {number}");
            nextIndex += 1;
        }
    }

    public string searchContact(string search)
    {
        using (StreamReader sr = new StreamReader(Path))
        {
            string line = sr.ReadLine();
            while (line!=null)
            {
                if (line.Contains(search))
                {
                    string number = line.Split(" | ")[2];
                    return number;
                    break;
                }
                else
                {
                    line = sr.ReadLine();
                }

            }
            return "Contact not found";   
        }
    }

    public void DisplayContacts()
    {
        using (StreamReader sr = new StreamReader(Path))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}

class Program
{
    public static void Main(string[] args)
    {
        PhoneBook ph1 = new PhoneBook();
        //ph1.addContact("Churka", "+380793849434");
        //ph1.addContact("Hifnf eifj", "+3803758974453");
        //ph1.addContact("Vitya shufer", "+38053809285");

        Console.WriteLine(ph1.searchContact("Cumilla"));

        ph1.DisplayContacts();

    }
}