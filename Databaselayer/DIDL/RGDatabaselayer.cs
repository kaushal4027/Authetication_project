using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databaselayer.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Databaselayer.DIDL
{
    public static  class RGDatabaselayer
    {
        public static void RGDatabaselayers(this IServiceCollection services, IConfiguration configuration )
        {
            services.AddDbContext<ProDBContext>(Options => Options.UseNpgsql(configuration.GetConnectionString("POSDATA")));


        }

        
    }
}
