using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using wpf_login.Models;
using wpf_login.Services;

namespace wpf_login.Services
{
    public class UserService: IUserService
    {
        private readonly AppDbContext context;
        public UserService (AppDbContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User> RegisterAsync(User user)
        {
            if(await UserExistsAsync(user.Username))
            {
                throw new InvalidOperationException($"Kullanıcı adı '{user.Username}' zaten bulunuyor");
            }
            context.User_table.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await context.User_table.AnyAsync(u => u.Username == username);
        }

        //public async Task<User> AuthenticateAsync(string username, string hashesPassword)
        //{
        //    // bu fonksiyon db'de username var mı yok mu sorgular yoksa null döner ve ona göre işlem yapılır
        //    var user = await context.User_table.FirstOrDefaultAsync(u => u.Username == username);

        //    if (user == null )
        //    {
        //        return null;
        //    }
        //    return user;
        //}

        public async Task<User?> GetUserByUsernameAsync(string email)
        {
            return await context.User_table.FirstOrDefaultAsync(u => u.Email== email);
        }

        public async Task<bool> UpdateUserAsync(User updatedUser)
        {
            try
            {
                var existingUser = await context.User_table.FindAsync(updatedUser.Id);
                if (existingUser == null) return false;

                context.Entry(existingUser).CurrentValues.SetValues(updatedUser);
                return await context.SaveChangesAsync() > 0;

            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await context.User_table.FindAsync(userId);
                if(user == null) return false;

                context.User_table.Remove(user);
                return await context.SaveChangesAsync() > 0;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<List<User>> GetAllUsersExceptMeAsync(int currentUserId)
        {
            return await context.User_table.Where(u=>u.Id != currentUserId).ToListAsync();

        }


    }
}
