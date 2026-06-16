using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;

namespace zd2_Vysotskiy
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Contact> contacts = new List<Contact>();
        PhoneBook phoneBook = new PhoneBook();
        string file = "contacts.csv";
        public MainWindow()
        {
            InitializeComponent();
            UpdateList();
            UpdateCount();
        }
        private void UpdateList()//Обновление привязки таблицы
        {
            contacts = phoneBook.GetContacts();
            gridContacts.ItemsSource = null;
            gridContacts.ItemsSource = contacts;
            UpdateCount();
        }
        private void UpdateCount()//Обновление количества контактов
        {
            labelContact.Content = $"Контактов: {phoneBook.GetCount()}";
        }
        private void buttonLoad_Click(object sender, RoutedEventArgs e)//Загрузка таблицы
        {
            try
            {
                PhoneBookLoader.Load(phoneBook, file);
                UpdateList();
            }
            catch
            {
                MessageBox.Show("Ошибочка");
            }
        }

        private void buttonSave_Click(object sender, RoutedEventArgs e)//Сохранение таблицы
        {
            try
            {
                PhoneBookLoader.Save(phoneBook, file);
            }
            catch
            {
                MessageBox.Show("Ошибочка");
            }
            
        }

        private void Exit_Click(object sender, RoutedEventArgs e)//Выход из программы
        {
            Close();
        }

        private void addContact_Click(object sender, RoutedEventArgs e) //Добавление контакта
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите недостающие данные");
                return;
            }
            if (contacts.Where(t => t.Name == txtName.Text && t.Phone == txtPhone.Text).ToList().Count > 0)
            {
                MessageBox.Show("Контакт уже существует");
                return;
            }
            else if (contacts.Where(t => t.Phone == txtPhone.Text && t.Name != txtName.Text).ToList().Count > 0)
            {
                MessageBox.Show("Данный номер телефона уже используется");
                return;
            }
            phoneBook.AddContact(txtName.Text, txtPhone.Text);
            UpdateList();
        }

        private void deleteContact_Click(object sender, RoutedEventArgs e)//Удаление
        {
            if (gridContacts.SelectedItem == null)
            {
                MessageBox.Show("Выберите поле для удаления");
                return;
            }

            Contact selectedContact = (Contact)gridContacts.SelectedItem;
            string name = selectedContact.Name;

            phoneBook.DeleteContact(name);
            UpdateList();
            MessageBox.Show($"Контакт {name} удалён");
        }

        private void findName_Click(object sender, RoutedEventArgs e)//Нахождение по имени
        {
            if (string.IsNullOrWhiteSpace(txtNameFind.Text))
            {
                MessageBox.Show("Введите имя для поиска");
                return;
            }
            var res = phoneBook.FindContactName(txtNameFind.Text);
            if (res.Count == 0)
            {
                MessageBox.Show("Результатов не найдено");
                UpdateList();
            }
            else
            {
                UpdateList();
                MessageBox.Show($"Найдены {res.Count()} контактов");
            }
        }

        private void findPhone_Click(object sender, RoutedEventArgs e)//Нахождение по телефону
        {
            if (string.IsNullOrWhiteSpace(txtPhoneFind.Text))
            {
                MessageBox.Show("Введите телефон для поиска");
                return;
            }
            var res = phoneBook.FindContactPhone(txtPhoneFind.Text);
            if (res.Count == 0)
            {
                MessageBox.Show("Результатов не найдено");
                UpdateList();
            }
            else
            {
                UpdateList();
                MessageBox.Show($"Найдены {res.Count()} контактов");
            }
        }

    }
}
