using DemoVeterinaria.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для PiyomWindow.xaml
    /// </summary>
    /// 
    public partial class PiyomWindow : Window
    {
        DemoContextVetinaria db = new DemoContextVetinaria();
        ObservableCollection<Priyom> priyoms = new ObservableCollection<Priyom>();
        public PiyomWindow()
        {
            InitializeComponent();
            db.Priyoms.Include(o => o.Pets)
                .Include(u => u.Services)
                .Load();
            priyoms = db.Priyoms.Local.ToObservableCollection();
            PriyomList.ItemsSource = priyoms;
            if (LoginUser.Role == "Менеджер")
            {
                NoManager.Visibility = Visibility.Collapsed;
            }
        }

        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Priyom o)
            {
                AddPriyom w = new AddPriyom();

                w.ListPets.ItemsSource = db.Petss.ToList();
                w.LisServices.ItemsSource = db.Servicess.ToList();
                w.DataContext = o;
                w.ShowDialog();

                try
                {

                    if (string.IsNullOrWhiteSpace(o.Target))
                    {
                        MessageBox.Show("Некорректный ввод: поле не может быть пустым.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении данных:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddPriyom_Click(object sender, RoutedEventArgs e)
        {
            Priyom o = new Priyom();
            AddPriyom w = new AddPriyom();

            w.ListPets.ItemsSource = db.Petss.ToList();
            w.LisServices.ItemsSource = db.Servicess.ToList();
            w.DataContext = o;

            if (w.ShowDialog() == true)
            {
                priyoms.Add(o);
                db.SaveChanges();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
