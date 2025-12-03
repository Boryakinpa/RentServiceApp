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
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using RentServiceApp.DBModels;

namespace RentServiceApp
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private RentServiceContext _context = new RentServiceContext();
        public string Login { get; set; }
        public string Password { get; set; }
        public Employee User { get; set; }
        public AuthWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void ButtonGuest_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(Roles.Guest, _context, new Employee
            {
                FullName = string.Empty,
                Id = -1,
                Login = string.Empty,
                Password = string.Empty,
                Role = _context.Roles.FirstOrDefault(x => x.Id == 4)
            }).Show();
            this.Close();
        }

        private void ButtonAuth_Click(object sender, RoutedEventArgs e)
        {
            Login = "94d5ous@gmail.com";
            Password = "uzWC67";
            if (_context.Employees.AsNoTracking().Include(i => i.Role).FirstOrDefault(x => x.Login.Equals(Login)) is Employee user)
            {
                if (user.Password == Password)
                {
                    new MainWindow((Roles)user.RoleId, _context, user).Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный пароль", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Пользователь не найден", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
