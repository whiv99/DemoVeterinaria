using DemoVeterinaria.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DemoVeterinaria
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            DemoContextVetinaria db = new DemoContextVetinaria();


            Owner owner = db.Owners.FirstOrDefault(u =>
                        u.Login == txtLogin.Text
                        && u.Pass == txtPass.Text);

            // Если пользователь не найден — выводим сообщение об ошибке и выходим из метода
            if (owner == null)
            {
                MessageBox.Show("Ошибка в логине/пароле!");
                return;
            }


            LoginUser.FIO = owner.FIO;
            LoginUser.Role = owner.Role;


            MainWindow w = new MainWindow();

            w.Show();
            this.Close();
        }
    }
}
