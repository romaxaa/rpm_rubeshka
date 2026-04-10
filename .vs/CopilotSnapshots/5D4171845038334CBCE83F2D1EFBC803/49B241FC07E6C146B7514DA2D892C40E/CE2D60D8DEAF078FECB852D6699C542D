using System;
using System.Windows;

namespace rubeshka_v2
{
    public partial class App : Application
    {
        // Инициализируем в static конструкторе - это выполнится ДО любого кода приложения
        static App()
        {
            try
            {
                // Загружаем провайдер ДО создания главного окна
                DatabaseInitializer.EnsureInitialized();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Критическая ошибка инициализации базы данных:\n\n{ex.Message}",
                    "Ошибка инициализации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Stop);
                Current.Shutdown(1);
            }
        }
    }
}

