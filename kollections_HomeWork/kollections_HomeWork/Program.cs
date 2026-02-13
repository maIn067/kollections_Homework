using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollections_HomeWork
{
    internal class Program
    {
        static Hashtable phonebook = new Hashtable();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("1. Добавить контакт (Фамилия и Телефон)");
                Console.WriteLine("2. Удалить контакт по фамилии");
                Console.WriteLine("3. Найти телефон по фамилии");
                Console.WriteLine("4. Найти фамилию по телефону");
                Console.WriteLine("5. Показать все контакты");
                Console.WriteLine("6. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddContact();
                        break;
                    case "2":
                        RemoveContact();
                        break;
                    case "3":
                        FindPhoneByName();
                        break;
                    case "4":
                        FindNameByPhone();
                        break;
                    case "5":
                        ShowAllContacts();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void AddContact()
        {
            Console.Write("Введите фамилию: ");
            string name = Console.ReadLine().Trim();
            if (phonebook.ContainsKey(name))
            {
                Console.WriteLine("Контакт с такой фамилией уже существует.");
                return;
            }
            Console.Write("Введите номер телефона: ");
            string phone = Console.ReadLine().Trim();
            phonebook.Add(name, phone);
            Console.WriteLine("Контакт успешно добавлен!");
        }

        static void RemoveContact()
        {
            Console.Write("Введите фамилию контакта для удаления: ");
            string name = Console.ReadLine().Trim();

            if (phonebook.ContainsKey(name))
            {
                phonebook.Remove(name);
                Console.WriteLine("Контакт успешно удален!");
            }
            else
            {
                Console.WriteLine("Контакт с такой фамилией не найден.");
            }
        }

        static void FindPhoneByName()
        {
            Console.Write("Введите фамилию для поиска: ");
            string name = Console.ReadLine().Trim();

            if (phonebook.ContainsKey(name))
            {
                Console.WriteLine($"Телефон: {phonebook[name]}");
            }
            else
            {
                Console.WriteLine("Контакт с такой фамилией не найден.");
            }
        }

        static void FindNameByPhone()
        {
            Console.Write("Введите номер телефона для поиска: ");
            string phone = Console.ReadLine().Trim();
            bool found = false;
            foreach (DictionaryEntry entry in phonebook)
            {
                if (entry.Value.ToString() == phone)
                {
                    Console.WriteLine($"Фамилия: {entry.Key}");
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Console.WriteLine("Контакт с таким номером телефона не найден.");
            }
        }

        static void ShowAllContacts()
        {
            if (phonebook.Count == 0)
            {
                Console.WriteLine("Записная книжка пуста.");
                return;
            }

            Console.WriteLine("\nСписок всех контактов:");
            foreach (DictionaryEntry entry in phonebook)
            {
                Console.WriteLine($"Фамилия: {entry.Key}, Телефон: {entry.Value}");
            }
        }
    }
}
