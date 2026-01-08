using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace wpf_login.ViewModels
{
    // Tüm ViewModel'lerin miras alacağı temel sınıf
    public class ViewModelBase : ObservableObject, INotifyPropertyChanged
    {
        //public event PropertyChangedEventHandler PropertyChanged;


        //// View'a özelliğin değiştiğini bildiren metot
        //protected virtual void OnPropertyChanged(string propertyName)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //}

        //protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        //{
        //    if (Equals(field, value))
        //    {
        //        return false;
        //    }
        //    field = value;
        //    OnPropertyChanged(propertyName);
        //    return true;
        //}

    }
}
