using MediatrLibTest.Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace MediatrLibTest.Infrastructure.Persistence
{
    public class ApplicationDBContext : DbContext
    {
        public DbSet<User> users => Set<User>();
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): base(options)
        {
            
        }
    }
}