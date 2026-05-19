using ApiPersona.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiPersona.Infrastructure.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
    }
}