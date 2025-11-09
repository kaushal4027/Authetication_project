using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databaselayer.Model;
using Microsoft.EntityFrameworkCore;

namespace Databaselayer.DB
{
    public class ProDBContext:DbContext
    {

        public ProDBContext(DbContextOptions<ProDBContext>options):base(options)
        {
        }

        public DbSet<Usermaster> UserMS { get; set; }

        public DbSet<Categorymaster> categoryMS { get; set; }
    }
}
