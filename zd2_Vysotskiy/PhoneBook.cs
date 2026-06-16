using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Vysotskiy
{
    class PhoneBook
    {
        List<Contact> contacts = new List<Contact>();
        public PhoneBook()
        {
            contacts = new List<Contact>();
        }
        public void Clear()//Очистка списка
        {
            contacts.Clear();
        }
        public List<Contact> FindContactName(string name)//Поиск контакта по имени
        {
            return contacts.Where(n => n.Name.ToLower().Contains(name.ToLower())).ToList();
        }
        public List<Contact> FindContactPhone(string phone)//Поиск контакта по телефону
        {
            return contacts.Where(n => n.Phone.ToLower().Contains(phone.ToLower())).ToList();
        }
        public void AddContact(string name, string phone)//Добавление контактов с помощью отдельных имени и телефона
        {
            contacts.Add(new Contact(name, phone));
        }
        public void AddContact(Contact contact)//Добавление контактов с помощью объекта класса
        {
            contacts.Add(contact);
        }
        public void DeleteContact(int index)//Удаление контактов по индексу
        {
            if (index >= 0 && index < contacts.Count)
            {
                contacts.RemoveAt(index);
            }
        }
        public void DeleteContact(string name)//Удаление контактов по имени
        {
            contacts.RemoveAll(n => n.Name == name);
        }
        public int GetCount()//Количество контактов
        {
            return contacts.Count();
        }
        public List<Contact> GetContacts()//Получение списка контактов
        {
            return contacts;
        }
    }
}
