using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using wpf_login.Messages;
using wpf_login.Models;
using wpf_login.Services;

namespace wpf_login.ViewModels
{
    public partial class EditingProfileViewModel : ViewModelBase
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IUserService userService;

        [ObservableProperty]
        private User _editingUser;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public EditingProfileViewModel(ICurrentUserService currentUserService, IUserService userService)
        {
            this.userService = userService;
            this.currentUserService = currentUserService;

            var current_user = currentUserService.CurrentUser;

            EditingUser = new User
            {
                Id = current_user.Id,
                Username = current_user.Username,
                Email = current_user.Email,
                Password = current_user.Password,
                Birth_date = current_user.Birth_date,
                Registration_data = current_user.Registration_data
            };
            this.userService = userService;
        }

        [RelayCommand]
        private async Task SaveChanged()
        {
            bool isSucces = await userService.UpdateUserAsync(EditingUser);


            if (isSucces)
            {
                currentUserService.CurrentUser.Email = EditingUser.Email;
                currentUserService.CurrentUser.Username = EditingUser.Username;

                WeakReferenceMessenger.Default.Send(new UserUpdateMessage(currentUserService.CurrentUser));
                ErrorMessage = "Değişiklikler kaydedildi";
            }
            else
            {
                ErrorMessage = "Vb'ye kaydedilemedi";
            }
        }

        [RelayCommand]
        private async Task DeleteAccount()
        {
            var result = MessageBox.Show("hesabınız  kalıcı olarak silenecek ", "emin misiniz ", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if(result == MessageBoxResult.Yes)
            {

                int userId = currentUserService.CurrentUser.Id;
                bool isSucces = await userService.DeleteUserAsync(userId);

                if (isSucces)
                {
                    currentUserService.CurrentUser = null;
                    WeakReferenceMessenger.Default.Send(new LogoutMessage());
                }
                else
                {
                    ErrorMessage = "Hesap silinemedi";
                }

            }   
        }
    }
}
