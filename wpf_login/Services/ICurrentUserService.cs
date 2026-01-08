using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf_login.Models;

namespace wpf_login.Services
{
    public interface ICurrentUserService 
    {
        User? CurrentUser { get; set; }
    }
}
