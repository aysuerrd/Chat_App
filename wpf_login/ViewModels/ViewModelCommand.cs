using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace wpf_login.ViewModels
{
    public class ViewModelCommand : ICommand
    {
        public readonly Action<object> _executeAction;
        public readonly Predicate<object> _canExecuteAction;

        // yapıcı metot (constructor)
        // burada  eğerki canExecuteAction opsiyonel olarak doldurmasaydık kendimiz bu contructora yönlendirirken canExecuteAction değerini de atayıp göndermemiz gerekecekti.
        public ViewModelCommand (Action<object> executeAction, Predicate<object> canExecuteAction = null)
        {
            _executeAction = executeAction ?? throw new ArgumentNullException(nameof(executeAction));
            _canExecuteAction = canExecuteAction;
        }

        // Command'ın çalışığ çalışmayacağıın kontrol eden olay
        public event EventHandler CanExecuteChanged
        {
            //buton aktiflik durumunu wpf sistemi tarafından kontrol edilir(odak değişimi, fare hareketi gibi)
            //ama bu sinyal veri bağlama değişikliklerinde otomatik olarak tetiklenmez.
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        // burada anlatılmak istenen. bu kodu HARİCİ olarak kısıtlayan bir durum yoksa  true gönderecek  ve her zaman buton çalışabilir olacak.
        // burada || bu bir (kısa devre) olayıdır. _canExecuteAction metodunu çalıştırmamasının sebebi ilk ifadenin doğru olup kısa devre olmasıdır.
        public bool CanExecute(object parameter)
        {
            return _canExecuteAction == null || _canExecuteAction(parameter);
        }
        public void Execute(object parameter)
        {
            _executeAction(parameter);
        }
        public void NotifyCanExecuteChanged()
        {
            // bu komut CommandManager'a tüm komutların CanExecute durumunu kontrol et sinyalini gönderir
            // bu sinyal CommandManager.RequerySuggested olayını tetikler 
            CommandManager.InvalidateRequerySuggested();
        }
    }
    
}
