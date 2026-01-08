using System.Configuration;
using System.Security.AccessControl;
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
using wpf_login.Services; // INavigationService ve NavigationService sınıflarınızın bulunduğu yer
using wpf_login.ViewModels;
using wpf_login.Views;

namespace wpf_login
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly INavigationService _navigationService;
        private readonly MainViewModel mainVM;

        public MainWindow(MainViewModel mainVM, INavigationService navigationService)
        {
            InitializeComponent();

            this.mainVM = mainVM;
            _navigationService = navigationService;

            this.DataContext = mainVM;
            _navigationService.Initialize(MainFrame);
            mainVM.NavigateToLogin();

           
        }
    }
}