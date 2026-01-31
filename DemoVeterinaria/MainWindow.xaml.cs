using DemoVeterinaria.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoVeterinaria
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DemoContextVetinaria db = new DemoContextVetinaria();
        ObservableCollection<Pets> pets = new ObservableCollection<Pets>();
        public MainWindow()
        {
            InitializeComponent();
            db.Petss.Load();
            pets = db.Petss.Local.ToObservableCollection();
            ListPets.ItemsSource = pets;
            List<string> spec = new List<string>();
            spec.Add("Все категории");
            spec.Add("кошка");
            spec.Add("кот");
            spec.Add("собака"); 
            spec.Add("попугай");
            ListSpecies.ItemsSource = spec;
            ListSpecies.SelectedIndex = 0;

            txtUser.Text = LoginUser.FIO + "\n" + LoginUser.Role;


            if (LoginUser.Role == "Клиент")
            {
                NoClient.Visibility = Visibility.Collapsed; // скрываем блок, недоступный клиенту
                this.Height = 500;                          // меняем высоту окна
            }

            // Если зашёл менеджер — скрываем блок, недоступный менеджеру
            if (LoginUser.Role == "Менеджер")
            {
                NoManager.Visibility = Visibility.Collapsed;
            }
        }

        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Pets p)
            {
                AddPets w = new AddPets();
                w.DataContext = p;
                w.ShowDialog();
                try
                {

                    if (string.IsNullOrWhiteSpace(p.Poroda))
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

        private void AddPets_Click(object sender, RoutedEventArgs e)
        {
            Pets p = new Pets();
            AddPets w = new AddPets();
            w.DataContext = p;
           
            if (w.ShowDialog() == true)
            {
                try
                {
                    pets.Add(p);
                    db.SaveChanges();

                    MessageBox.Show("Объект успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Piyom_Click(object sender, RoutedEventArgs e)
        {
            PiyomWindow w = new PiyomWindow();
            w.ShowDialog();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                ListPets.ItemsSource = pets;
            }
            var List = pets.Where(
                p => p.Poroda.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                p.PetsName.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase) ||
                p.Species.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            ListPets.ItemsSource = List;
        }

        private void Vozrastanie_Click(object sender, RoutedEventArgs e)
        {
            pets = new ObservableCollection<Pets>(pets.OrderBy(p => p.Data));
            ListPets.ItemsSource = pets;
        }

        private void Ubvanie_Click(object sender, RoutedEventArgs e)
        {
            pets = new ObservableCollection<Pets>(pets.OrderByDescending(p => p.Data));
            ListPets.ItemsSource = pets;
        }

        private void ListSpecies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListSpecies.SelectedItem.ToString() == "Все категории")
            {
                ListPets.ItemsSource = pets;
                return;
            }

            // Фильтруем товары по выбранной категории
            var list = pets.Where(p =>
                p.Species == ListSpecies.SelectedItem.ToString()).ToList();

            // Отображаем результат фильтрации
            ListPets.ItemsSource = list;
        }
    }
}