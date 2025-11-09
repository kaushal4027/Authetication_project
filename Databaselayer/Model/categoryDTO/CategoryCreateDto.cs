using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Databaselayer.Model.categoryDTO
{
    public class CategoryCreateDto
    {
        public string CATName { get; set; }
        public string CATDescription { get; set; }
        public IFormFile CATIamge { get; set; }  // This will allow file upload
    }
}
