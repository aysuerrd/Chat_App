using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using wpf_login.Models;
using wpf_login.Services;
using wpf_login.Views;

namespace wpf_login.ViewModels
{
    //public class RegisterViewModel : ViewModelBase
    //{
    //    private readonly INavigationService _navigationService;
    //    private readonly IMessenger messenger;

    //    public ICommand NavigateToLoginCommand {  get; }
    //    public ICommand RegisterButton { get; }



    //    /// kullanıcının gördüğü, kullanıcıya sunulan kısım
    //    public List<int> AvailableYears { get; } = Enumerable.Range(DateTime.Now.Year - 100, 101).Reverse().ToList();
    //    public List<int> AvailableMonths { get; } = Enumerable.Range(1,12).ToList();
    //    // bu yukarıdaki iki satırda eşitlikten sonrasını yazmayıp da RegisterViewModel() içerisinde AvailableMonths = Enumerable.Range(1,12).ToList(); yazılabilirdi.

    //    private ObservableCollection<int> _availabledays;
    //    public ObservableCollection<int> AvailableDays
    //    {
    //        get => _availabledays;
    //        set => SetProperty(ref _availabledays, value);
    //    }
    //    /////////

    //    // kullanıcı seçimleri
    //    private int? _selectedYears;
    //    public int? SelectedYears
    //    {
    //        get => _selectedYears;
    //        set
    //        {
    //            if(SetProperty(ref _selectedYears, value))
    //            {
    //                UptadeDayinMonths();
    //            }
    //        }
    //    }

    //    private int? _selectedMonths;
    //    public int? SelectedMonths
    //    {
    //        get => _selectedMonths;
    //        set
    //        {
    //            if(SetProperty(ref _selectedMonths, value))
    //            {
    //                UptadeDayinMonths();
    //            }
    //        }
    //    }

    //    private int? _selectedDays;
    //    public int? SelectedDays
    //    {
    //        get => _selectedDays;
    //        set => SetProperty(ref _selectedDays, value);
    //    }

    //    private void UptadeDayinMonths()
    //    {
    //        if (_selectedMonths == null || _selectedYears == null)
    //        {
    //            // 
    //            return;
    //        }
    //        int year = _selectedYears.Value;
    //        int month = _selectedMonths.Value;
    //        try
    //        {
    //            int dayinmoth = DateTime.DaysInMonth(year, month);
    //            if (_selectedDays > dayinmoth)
    //            {
    //                SelectedDays = null;
    //            }
    //            AvailableDays.Clear();
    //            for (int i = 1; i<= dayinmoth; i++)
    //            {
    //                AvailableDays.Add(i);
    //            }
    //        }
    //        catch (ArgumentOutOfRangeException) { }
    //    }


    //    private bool _kullaniciSozlesmeOnayi = false;

    //    public bool UserAgreement
    //    {
    //        get => _kullaniciSozlesmeOnayi;
    //        // buradaki value = kullancıdan gelen değer.
    //        set
    //        {
    //            if(SetProperty(ref _kullaniciSozlesmeOnayi, value))
    //            {
    //                ((ViewModelCommand)RegisterButton).NotifyCanExecuteChanged();
    //            }
    //        }
    //    }



    //    public RegisterViewModel(INavigationService navigationService, IMessenger messenger)
    //    {

    //        _navigationService = navigationService;
    //        this.messenger = messenger;
    //        //AvailableYears = Enumerable.Range(DateTime.Now.Year - 100, 101).Reverse().ToList();
    //        //AvailableMonths = Enumerable.Range(1, 12).ToList();
    //        AvailableDays = new ObservableCollection<int>(Enumerable.Range(1,31));

    //        NavigateToLoginCommand = new ViewModelCommand(p => ExecuteNavigateToLogin());
    //        RegisterButton = new ViewModelCommand(ExecuteRegister, CanExecuteRegister);
    //    }

    //    private bool CanExecuteRegister(object parameter)
    //    {
    //        return UserAgreement;
    //    }
    //    private void ExecuteRegister(object parameter)
    //    {
    //        _navigationService.NavigateToViewModel<AnasayfaViewModel>();
    //    }

    //    private void ExecuteNavigateToLogin()
    //    {
    //        _navigationService.NavigateToViewModel<LoginViewModel>();
    //        messenger.Send(new WindowTitleMessage("Giriş Yap"));
    //    }

    //}


    public partial class RegisterViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IMessenger _messenger;
        private readonly IUserService _userService;
        private readonly IPasswordHasher _passwordHasher;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _email;
        
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _username;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private string _password;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
        private bool _userAgreement =false;

        public List<int> AvailableYears { get; } = Enumerable.Range(DateTime.Now.Year - 100, 101).Reverse().ToList();
        public List<int> AvailableMonths { get; } = Enumerable.Range(1, 12).ToList();

        [ObservableProperty]
        private ObservableCollection<int> _availableDays = new();

        [ObservableProperty]
        private int? _selectedYear;

        [ObservableProperty]
        private int? _selectedMonth;

        [ObservableProperty]
        private int? _selectedDay;


        public RegisterViewModel(INavigationService navigationService, IMessenger messenger, IUserService userService, IPasswordHasher passwordHasher)
        {
            _navigationService = navigationService;
            _messenger = messenger;
            _userService = userService;
            _passwordHasher = passwordHasher;

            UpdateDays();
        }

        partial void OnSelectedYearChanged(int? value) => UpdateDays();
        partial void OnSelectedMonthChanged(int? value) => UpdateDays();

        private void UpdateDays()
        {
            if (SelectedYear == null || SelectedMonth == null) return;
            int daysInMonth = DateTime.DaysInMonth(SelectedYear.Value, SelectedMonth.Value);
            AvailableDays.Clear();
            for(int i = 1; i<= daysInMonth; i++) AvailableDays.Add(i);
        }


        [RelayCommand(CanExecute= nameof(CanRegister))]
        private async Task RegisterAsync()
        {
            try
            {
                string hashPassword = _passwordHasher.HashPassword(Password);

                DateTime localtime = new DateTime(SelectedYear.Value, SelectedMonth.Value, SelectedDay.Value);
                DateTime utctime = DateTime.SpecifyKind(localtime, DateTimeKind.Utc);

                var newUser = new User
                {
                    Username = Username,
                    Email = Email,
                    Password = hashPassword,
                    Birth_date = utctime,
                    Registration_data = DateTime.UtcNow
                };

                await _userService.RegisterAsync(newUser);

                _navigationService.NavigateToViewModel<AnasayfaViewModel>();
            }
            catch (Exception)
            {


                throw;
            }
        }

        private bool CanRegister()
        {
            return UserAgreement && !string.IsNullOrWhiteSpace(Username) &&
                !string.IsNullOrWhiteSpace(Email) &&
                !string.IsNullOrWhiteSpace(Password) &&
                SelectedDay != null &&
                SelectedMonth != null &&
                SelectedYear != null &&
                Password.Length >= 8;
        }

        [RelayCommand]
        private void NavigateToLogin()
        {
            _navigationService.NavigateToViewModel<LoginViewModel>();
            _messenger.Send(new WindowTitleMessage("Giriş Yap"));
        }

    }
}
