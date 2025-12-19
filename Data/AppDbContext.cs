using HandyGo.web.Models;
using Microsoft.EntityFrameworkCore;
using HandyGo.web.Models;

namespace HandyGo.web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        //ربط موديل الريكويست
        public DbSet<Request> Requests { get; set; }

    

    // ربط الرسايل
    public DbSet<Message> Messages { get; set; }

    }
    }
