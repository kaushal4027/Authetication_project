using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer.BIDL
{
    public static class RGBusinesslayer
    {
        public static void RGBusinesslayers(this IServiceCollection services , IConfiguration configuration) 
        {
            services.AddScoped<IUserINF, RegisterUserService>();
            services.AddScoped<ICategoryINF, CategoryService>();
        }
    }
}
