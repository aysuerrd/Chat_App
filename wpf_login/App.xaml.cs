using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;
using wpf_login.Services;
using wpf_login.ViewModels;

using Microsoft.EntityFrameworkCore;


namespace wpf_login
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // IHost, IoC Container'ı ve uygulamanın ömrünü yönetir
        private readonly IHost _host;

        private const string ConnectionString = "Host= localhost; Port = 5432;  Database=wpf_login_db; Username=postgres; Password=123123";


        public App()
        {
            // Host Builder oluşturulur ve tüm servisler burada kaydedilir
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices(services =>
                {
                    ConfigureServices(services);
                })
                .Build();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            
            // tek örnek oluşturulur ve her zaman aynı instance verilir
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IMessenger, WeakReferenceMessenger>();
            services.AddSingleton<ICurrentUserService, CurrentUserService>();

            //her seferinde yeni instance oluşturulur
            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddTransient<AnasayfaViewModel>();
            services.AddTransient<WelcomeViewModel>();
            services.AddTransient<EditingProfileViewModel>();
            services.AddTransient<SearchFriendsViewModel>();
            services.AddTransient<IPasswordHasher, PasswordHasher>();
            services.AddTransient<IUserService, UserService>();

            // ... (Diğer tüm ViewModeller buraya eklenecek) ...

            //  anapemcereyei kaydettik Singleton çünkü tek bir MainWindow olacak
            services.AddSingleton<MainWindow>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(ConnectionString);
            });
                

        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync(); // Host'u başlat

            // IoC Container'dan MainWindow'u iste. Tüm bağımlılıkları (henüz yok) 
            // container otomatik olarak verecektir.
            var mainWindow = _host.Services.GetService<MainWindow>();

            // XAML'deki StartupUri'yi App.xaml'den silmeyi unutmayın!
            mainWindow.Show();

            base.OnStartup(e);
        }

        // Uygulama Kapatıldığında
        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync(TimeSpan.FromSeconds(5));
            }
            base.OnExit(e);
        }
    }

}
