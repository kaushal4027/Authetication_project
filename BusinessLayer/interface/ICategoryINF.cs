using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databaselayer.Model;
using Databaselayer.Model.categoryDTO;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer
{
    public interface ICategoryINF
    {
        Task<IEnumerable<Categorymaster>> categorylistAsync();

        Task<string> categorycreateAsync(CategoryCreateDto categorymaster,IFormFile file);

        Task<Categorymaster> categorygetidAsync(int id);

        Task<string> categoryEditAsync(Categorymaster categorymaster);

        Task<string> Deletecategory(int id);


    }
}
