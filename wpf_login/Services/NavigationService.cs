using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace wpf_login.Services
{
    public class NavigationService : INavigationService
    {
        private Frame _frame;
        private readonly IServiceProvider serviceProvider;

        public void Initialize(Frame frame)
        {
            _frame = frame ?? throw new ArgumentNullException(nameof(frame));
        }

        // buradaki işlem sebebi app.xaml.cs'de belirttiğimiz viewmodeller karşılık gelen view'lar
        // bunları manuel olarak belirtiyoruz(eşleşme sözlüğü)
        private readonly Dictionary<Type, Type> ViewModelToViewMapping = new()
        {
            {typeof(ViewModels.LoginViewModel), typeof(Views.Login) },
            {typeof(ViewModels.RegisterViewModel), typeof(Views.Register) },
            {typeof(ViewModels.AnasayfaViewModel), typeof(Views.Anasayfa) }
        };

        public NavigationService(IServiceProvider serviceProvider)
        {
            // this ile yazılan field ile tanımladığımız. eşittirin sağ tarafındaki constructor'dan gelen parametre
            this.serviceProvider = serviceProvider;
        }

        public void NavigateToViewModel<TViewModel>() where TViewModel : class
        {
            if (_frame == null) throw new ArgumentNullException(nameof(Frame));

            Type viewModelType = typeof(TViewModel);

            if(!ViewModelToViewMapping.TryGetValue(viewModelType, out Type viewType))
            {
                throw new InvalidOperationException($"{viewModelType.Name} bu viewmodel için eşleşen bir view bulunamadı.");
            }
            // burada ioc container tarafından istediğimiz viewmodel'in bağımlılıkları alınır  ve direk olarak istediğimiz viewmodel'in constructorune enjekte edilir. artık yeni viewmodelimizi oluşturduk
            var viewModel = serviceProvider.GetRequiredService(viewModelType);
            if (Activator.CreateInstance(viewType) is not Page page)
            {
                throw new InvalidOperationException($"view tipi {viewType.Name} bir page değil. yani view değil");
            }
            page.DataContext = viewModel;
            _frame.Navigate(page);
        }


        



        /////ESKİ KOD---MANUEL KOD
        //<TPage> olarak yani generic olarak göstermemizin sebebi bu metodu her view için ayrı ayrı yazmak yerine bir  kez yazıp her yerde kullanabilmenizi sağlar.
        //public void NavigateTo<TPage>() where TPage : Page, new()
        //{
        //    if (_frame == null)
        //    {
        //        throw new InvalidOperationException("navigation frame is not initialize. ");
        //    }
        //    _frame.Navigate(new TPage());

        //}
        //public void NavigateTo(Page view, object viewModel)
        //{
        //    if(_frame == null)
        //    {
        //        throw new InvalidOperationException("navigation frame is not initialize. ");
        //    }
        //    view.DataContext = viewModel;
        //    _frame.Navigate(view);
        //}
    }
}
