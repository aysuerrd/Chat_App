using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf_login.Messages
{
    public record UserUpdateMessage(Models.User UpdateUser);
    public record LogoutMessage();
    
}
