using MagazXozTovar.Connect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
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
using MagazXozTovar.Pages;

namespace MagazXozTovar.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {

        public RegisterPage()
        {
            InitializeComponent();
            
        }

       

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
               string.IsNullOrWhiteSpace(FullNameTextBox.Text) || string.IsNullOrWhiteSpace(PhoneTextBox.Text) )
            {
                if (Connect.Connection.DB.Users.ToList().Any(x => x.Login == LoginTextBox.Text))
                {
                    MessageBox.Show("Логин занят");
                }
                else if (PasswordBox.Text.Length < 6 || !Regex.IsMatch(PasswordBox.Text, "[A-Z]") || !Regex.IsMatch(PasswordBox.Text, "[0-9]") || !Regex.IsMatch(PasswordBox.Text, "[0-9]"))
                {
                    MessageBox.Show("*\tМнимум 6 символов.\r\n*Минимум один символ верхнего регистра");
                }
                else if (EmailTextBox.Text.EndsWith("@mail.ru") || EmailTextBox.Text.EndsWith("@gmail.ru"))
                {
                    MessageBox.Show("Неправильно введена почта");
                }
                else
                {
                    var user = Connect.Connection.DB.Users.Add(new Connect.Users()
                    {
                        Login = LoginTextBox.Text,
                        Password = PasswordBox.Text,
                        Email = EmailTextBox.Text,
                        FullName = FullNameTextBox.Text,
                        Phone = PhoneTextBox.Text,
                        RoleId = 2 
                    }
                    );
                   
                    Connect.Connection.DB.SaveChanges();


                    MessageBox.Show("Регистрация успешна! Войдите в систему.");
                    NavigationService.GoBack();
                }

            }
            else
            {
                MessageBox.Show("Заполните все поля!");
                
            }
        }
    }
}
