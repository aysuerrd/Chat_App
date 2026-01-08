using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf_login.Models;

namespace wpf_login.Services
{
    // DbContext ef core'un temel görevlerini içeren bir  sınıftır.(sorgu atma, bağlantı kurma, değişiklik takibi gibi)
    public class AppDbContext : DbContext
    {
        // burada User adında c# dosyamızdaki yazdıklarımız sayesinde User_table adında bir tablo oluşturucaz.
        public DbSet<User> User_table { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
    }
}
