using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using wpf_login.Services;
using wpf_login.ViewModels;
using CommunityToolkit.Mvvm.Messaging;
using wpf_login.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;



namespace wpf_login.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        ////readlonly yapmamızın sebebi bu alana contructor içinde bir kez atama yapabileceğimiz anlamına gelir. değişkenin yaşam döngüsünü kısıtlamamıza yarar.
        //private readonly INavigationService _navigationService;
        //private readonly IMessenger messenger;

        //// kayıt  ol navigasyonu için ICommand nesnesi (yanlış anlamadıysam hyperlink'den bahsediyor command özelliği ile gitmemizi sağlayacak)
        //public ICommand NavigateToRegisterCommand {  get; }

        ////bir sınıfın ihtiyaç duyduğu servisler, o sınıf tarafından yaratılmaz. içerisinde constructor (yapıcı metot) ile sınıfa verilir.
        //public LoginViewModel(INavigationService navigationService, IMessenger messenger)
        //{
        //    _navigationService = navigationService;
        //    this.messenger = messenger;
        //    NavigateToRegisterCommand = new ViewModelCommand(p=>ExecuteNavigateToRegister());   
        //}
        //private void ExecuteNavigateToRegister()
        //{
        //    _navigationService.NavigateToViewModel<RegisterViewModel>();
        //    messenger.Send(new WindowTitleMessage("kayıt ol"));
        //}

        private readonly IUserService _userService;
        private readonly INavigationService _navigationService;
        private readonly IMessenger _messenger;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ICurrentUserService _currentUserService;

        [ObservableProperty]
        private string _errorMessage;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _username;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _email;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _password;

        public LoginViewModel(IUserService userService, INavigationService navigationService, IMessenger messenger, IPasswordHasher passwordHasher, ICurrentUserService currentUserService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _messenger = messenger ?? throw new ArgumentNullException(nameof(messenger));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        }


        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task LoginAsync()
        {
            ErrorMessage = string.Empty;
            var user = await _userService.GetUserByUsernameAsync(Email);
            if (user == null)
            {
                ErrorMessage = "böyle bir kullanıcı yok";
                return;
            }
            bool passwordValid = _passwordHasher.VerifyPassword(Password, user.Password);
            if (passwordValid)
            {
                _currentUserService.CurrentUser = user;
                _navigationService.NavigateToViewModel<AnasayfaViewModel>();
            }
            else
            {
                ErrorMessage = "hatalı şifre";
                return;
            }


        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        [RelayCommand]
        private void NavigateToRegister()
        {
            _navigationService.NavigateToViewModel<RegisterViewModel>();
            _messenger.Send(new WindowTitleMessage("Kayıt Ol"));
        }
    }
}
