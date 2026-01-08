using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf_login.Models;
using wpf_login.Services;

namespace wpf_login.ViewModels
{
    public class MainViewModel : ViewModelBase , IRecipient<WindowTitleMessage>
    {
        private string _currenWindowTitle = "UYGULAMA ADI";
        private readonly IMessenger messenger;
        public string CurrentWindowTitle
        {
            get => _currenWindowTitle;
            set => SetProperty(ref _currenWindowTitle, value);
        }

        private readonly INavigationService _navigationService;
        public MainViewModel(INavigationService _navigationService, IMessenger messenger)
        {
            // buradaki this alandaki nesneyi referans aldığımızı gösteriyor 
            this._navigationService = _navigationService;
            this.messenger = messenger;
            messenger.RegisterAll(this);
        }
        public void Receive(WindowTitleMessage message)
        {
            CurrentWindowTitle = message.Value;
        }

        public void NavigateToLogin()
        {
            _navigationService.NavigateToViewModel<LoginViewModel>();
            messenger.Send(new WindowTitleMessage("giriş yap"));
        }
    }
}
