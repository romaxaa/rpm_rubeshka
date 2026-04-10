using rubeshka_v2.Entity;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace rubeshka_v2
{
    public partial class MainWindow : Window
    {
        private Entities2 db;

        public MainWindow()
        {
            try
            {
                Debug.WriteLine("[UI] Инициализация MainWindow...");
                InitializeComponent();

                Debug.WriteLine("[UI] Создание контекста БД...");
                db = new Entities2();

                Debug.WriteLine("[UI] Загрузка данных...");
                LoadAllData();

                Debug.WriteLine("[UI] ✓ MainWindow инициализирована успешно");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI] ✗ Ошибка инициализации: {ex}");
                ShowError("Ошибка инициализации окна", ex);
            }
        }

        private void LoadAllData()
        {
            try
            {
                var teachers = db.Teachers.ToList();
                LoadData.ItemsSource = teachers;
                Debug.WriteLine($"[UI] ✓ Загружено {teachers.Count} учителей");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI] ✗ Ошибка загрузки данных: {ex}");
                ShowError("Ошибка загрузки данных", ex);
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = SearchBox.Text?.ToLower() ?? "";
                Debug.WriteLine($"[UI] Поиск: '{searchText}'");

                var result = db.Teachers.ToList()
                    .Where(t => t.LastName.ToLower().Contains(searchText));

                if (SortBox.SelectedIndex == 0)
                    result = result.OrderByDescending(t => t.FirstName);
                else if (SortBox.SelectedIndex == 1)
                    result = result.OrderBy(t => t.Speciality?.Title ?? "");

                LoadData.ItemsSource = result.ToList();
                Debug.WriteLine($"[UI] ✓ Результаты: {result.Count()}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[UI] ✗ Ошибка поиска: {ex}");
                ShowError("Ошибка при поиске", ex);
            }
        }

        private void ShowError(string title, Exception ex)
        {
            MessageBox.Show(
                $"{title}\n\n{ex.Message}",
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}