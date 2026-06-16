using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace zd2_Vysotskiy
{
    static class PhoneBookLoader
    {
        public static void Load(PhoneBook phoneBook, string fileName)//Загрузка файла
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("Файл не существует");
                return;
            }

            phoneBook.Clear();

            string[] lines = File.ReadAllLines(fileName);
            foreach (string a in lines)
            {
                if (string.IsNullOrWhiteSpace(a))
                {
                    continue;
                }
                string[] mas = a.Split(';');
                if (mas.Length >= 2)
                {
                    string name = mas[0];
                    string phone = mas[1];
                    phoneBook.AddContact(name, phone);
                }
            }
        }
        public static void Save(PhoneBook phoneBook, string fileName)//Сохранение файла
        {
            var contacts = phoneBook.GetContacts();
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                foreach (var c in contacts)
                {
                    sw.WriteLine($"{c.Name};{c.Phone}");
                }
            }
        }
    }
}
