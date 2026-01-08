using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using wpf_login.Messages;
using wpf_login.Models;
using wpf_login.Services;

namespace wpf_login.ViewModels
{
    public partial class AnasayfaViewModel : ViewModelBase
    {
        private readonly INavigationService navigationService;
        private readonly IMessenger messenger;
        private readonly ICurrentUserService currentUserService;
        private readonly IServiceProvider serviceProvider;

        [ObservableProperty]
        private string _welcomeMessage = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private object? _currentView;

        [ObservableProperty]
        private object? _sideView;

        [ObservableProperty]
        private User? _currentUser;

       
        

        public AnasayfaViewModel(INavigationService navigationService, IMessenger messenger, ICurrentUserService currentUserService, IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
            this.navigationService = navigationService;
            this.messenger = messenger;
            this.currentUserService = currentUserService;
            CurrentUser = currentUserService.CurrentUser;
            var user = currentUserService.CurrentUser;
            if (user != null)
            {
                //WelcomeMessage = $"Hoşgeldiniz, {user.Username}!";
                CurrentView = serviceProvider.GetRequiredService<WelcomeViewModel>();
            }

            // weak reference yaparak memory leak önledik. Messenger kullansaydık sayfa kapansa bile birbirlerini tutmaya devam edeceklerdi.
            WeakReferenceMessenger.Default.Register<UserUpdateMessage>(this, (recipient, message) =>
            {
                // arayüzü yenilemek için null yaptık sonra tekrar attık
                CurrentUser = null;
                CurrentUser = currentUserService.CurrentUser;
            });

            WeakReferenceMessenger.Default.Register<LogoutMessage>(this, (recipient, message) =>
            {
                navigationService.NavigateToViewModel<LoginViewModel>();
            });
        }

        [RelayCommand]
        private void ShowProfile()
        {
            CurrentView = serviceProvider.GetRequiredService<EditingProfileViewModel>();
        }

        [RelayCommand]
        private void Logout()
        {
            var result = MessageBox.Show("Çıkış yapıyorsunuz emin misiniz?", "Çıkış yap", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                currentUserService.CurrentUser = null;
                navigationService.NavigateToViewModel<LoginViewModel>();
            }

        }

        [RelayCommand]
        private void AddFriends()
        {
            SideView = serviceProvider.GetRequiredService<SearchFriendsViewModel>();

        }
    }
}
