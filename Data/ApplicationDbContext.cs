using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ToDoNew.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        //Only this 
        public DbSet<ToDoNew.Models.ToDo> ToDos { get; set; }



        //// Mewa danna epa malli mewa views neh ...  ethkota oya danna one 
        //public DbSet<ToDoNew.Models.RegisterView> RegisterViews { get; set; }
        //public DbSet<ToDoNew.Models.LoginView> LoginViews { get; set; }

    }
}
