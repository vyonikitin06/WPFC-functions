using System;
using System.Threading.Tasks;
using System.Windows;

namespace GraphApp
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                await DatabaseService.InitializeDatabaseAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД:\n{ex.Message}\n\n" +
                              "Убедитесь, что PostgreSQL запущен и пароль в DatabaseService правильный!",
                              "Ошибка инициализации",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                Shutdown(1);
            }
        }
    }
}