using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf_login.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public  string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime Birth_date { get; set; }
        public DateTime Registration_data { get;set; }
    }
}
