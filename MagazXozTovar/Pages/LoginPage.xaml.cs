using MagazXozTovar.Connect;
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

namespace MagazXozTovar.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public static Users User;
        public LoginPage()
        {
            InitializeComponent();
        }
       
        

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            User = Connect.Connection.DB.Users.ToList().Find(x => x.Login == txtLogin.Text && x.Password == txtPassword.Text);
            if (User != null)
            {
                //NavigationService.Navigate(new ()); //ну пока тут ничего нету
            }
            else
            {
                MessageBox.Show("Логин или пароль неверный!");
            }
        }

        private void Register_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
