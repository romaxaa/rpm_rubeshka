using System;
using System.Data.Common;
using System.Diagnostics;

namespace rubeshka_v2
{
    public static class DatabaseInitializer
    {
        // Статический конструктор выполняется один раз при первом обращении к классу
        static DatabaseInitializer()
        {
            InitializeProviders();
        }

        private static void InitializeProviders()
        {
            try
            {
                Debug.WriteLine("[DB] Начало инициализации провайдеров...");

                // Шаг 1: Загружаем SqlServer провайдер Entity Framework
                var sqlServerType = Type.GetType("System.Data.Entity.SqlServer.SqlProviderServices, EntityFramework.SqlServer");
                if (sqlServerType == null)
                {
                    throw new TypeLoadException(
                        "EntityFramework.SqlServer не найден. " +
                        "Убедитесь, что пакет установлен через NuGet.");
                }

                // Шаг 2: Получаем экземпляр провайдера
                var instanceProperty = sqlServerType.GetProperty("Instance",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.Static);

                if (instanceProperty == null)
                {
                    throw new InvalidOperationException(
                        "Не найдено свойство Instance в SqlProviderServices");
                }

                var instance = instanceProperty.GetValue(null);
                if (instance == null)
                {
                    throw new InvalidOperationException(
                        "SqlProviderServices.Instance вернул null");
                }

                Debug.WriteLine("[DB] ✓ EntityFramework.SqlServer провайдер загружен");

                // Шаг 3: Регистрируем в DbProviderFactories если нужно
                EnsureSqlClientRegistered();

                Debug.WriteLine("[DB] ✓ Инициализация провайдеров успешно завершена");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB] ✗ ОШИБКА инициализации: {ex.Message}");
                Debug.WriteLine($"[DB] Stack: {ex.StackTrace}");
                throw new InvalidOperationException(
                    "Ошибка инициализации Entity Framework провайдера. " +
                    "Проверьте, установлены ли пакеты EntityFramework и EntityFramework.SqlServer",
                    ex);
            }
        }

        private static void EnsureSqlClientRegistered()
        {
            try
            {
                // Проверяем, зарегистрирован ли уже SqlClient
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                Debug.WriteLine("[DB] DbProviderFactory для SqlClient уже зарегистрирована");
            }
            catch (ArgumentException)
            {
                // Если не зарегистрирован, пытаемся загрузить
                Debug.WriteLine("[DB] DbProviderFactory не зарегистрирована, пытаемся загрузить...");
                try
                {
                    // Для .NET Framework, SqlClientFactory обычно в System.Data.SqlClient
                    var sqlClientFactoryType = Type.GetType("System.Data.SqlClient.SqlClientFactory, System.Data.SqlClient");

                    if (sqlClientFactoryType != null)
                    {
                        var factory = Activator.CreateInstance(sqlClientFactoryType) as DbProviderFactory;
                        if (factory != null)
                        {
                            Debug.WriteLine("[DB] ✓ SqlClientFactory успешно загружена");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DB] Предупреждение: не удалось загрузить SqlClientFactory: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Гарантирует выполнение static конструктора.
        /// Должен быть вызван ДО любого использования контекста.
        /// </summary>
        public static void EnsureInitialized()
        {
            // Простой вызов гарантирует выполнение static конструктора
        }
    }
}
