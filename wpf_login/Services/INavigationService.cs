using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace wpf_login.Services
{
    public interface INavigationService
    {
        // manuel navigasyon
        //void NavigateTo<TPage>() where TPage : Page, new();
        //void NavigateTo(Page view, object viewModel);

        void Initialize(Frame frame);
        void NavigateToViewModel<TViewModel>() where TViewModel : class;

    }
}
