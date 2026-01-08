using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf_login.Models;
using wpf_login.Services;

namespace wpf_login.ViewModels
{
    public partial class SearchFriendsViewModel : ViewModelBase
    {
        private readonly IUserService userService;
        private readonly ICurrentUserService currentUserService;

        [ObservableProperty]
        private ObservableCollection<User> _otherUsers = new();
        public SearchFriendsViewModel(IUserService userService, ICurrentUserService currentUserService)
        {
            this.userService = userService;
            this.currentUserService = currentUserService;
            LoadUsers();
        }
        private async void LoadUsers()
        {
            var users = await userService.GetAllUsersExceptMeAsync(currentUserService.CurrentUser.Id);
            OtherUsers = new ObservableCollection<User>(users);
        }
    }
}
