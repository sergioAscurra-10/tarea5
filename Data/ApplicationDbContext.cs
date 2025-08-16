using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BotanicaPeru.Models;
using Microsoft.EntityFrameworkCore;

namespace BotanicaPeru.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Planta> Plantas { get; set; }
    }
}