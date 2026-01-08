using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf_login.Models;

namespace wpf_login.Services
{
    public interface IUserService
    {
        Task<User> RegisterAsync(User user);
        //Task<User> AuthenticateAsync(string username, string hashingPassword);
        Task<bool> UserExistsAsync(string username);

        Task<User?> GetUserByUsernameAsync(string email);

        Task<bool> UpdateUserAsync(User updatedUser);

        Task<bool> DeleteUserAsync(int userId);

        Task<List<User>> GetAllUsersExceptMeAsync(int currentUserId);

    }
}
