using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databaselayer.DB;
using Databaselayer.Model;
using Databaselayer.Model.categoryDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace BusinessLayer.Services
{
    public class CategoryService : ICategoryINF
    {
        private readonly ProDBContext _dbContext;
        private readonly IHostingEnvironment _IhostingEnvironment;
        
        public CategoryService(ProDBContext proDBContext, IHostingEnvironment IhostEnvironment)
        {
            _dbContext = proDBContext;
            _IhostingEnvironment = IhostEnvironment;
        }

        public async Task<IEnumerable<Categorymaster>> categorylistAsync()
        {
            var data = await _dbContext.categoryMS.ToListAsync();
            return data;
        }

        public async Task<string> categorycreateAsync(CategoryCreateDto categorymaster,List<IFormFile> file)
        {
            try
            {

                if (categorymaster != null)
                {
                    // **Upload Image**
                    var fileName = await UploadFileAsync(file);
                    if (fileName == null)
                    {
                        return "File upload failed";
                    }
                    var catdata = new Categorymaster {

                        CATName = categorymaster.CATName,
                        //catdata.CATIamge = fileName;
                        CATIamge = string.Join(";", fileName),
                        CATDescription = categorymaster.CATDescription,
                    };
                   await _dbContext.categoryMS.AddAsync(catdata);
                   await _dbContext.SaveChangesAsync();
                    return "success";
                }
                else
                {
                    return "Not Success";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


        public async Task<Categorymaster> categorygetidAsync(int id)
        {
            var catgetdata = await _dbContext.categoryMS.FirstOrDefaultAsync(Dep => Dep.Id == id);
            {
                if (catgetdata != null)
                {
                    return catgetdata;
                }
                else
                {
                    return null;
                }
            }

        }

        public async Task<string> categoryEditAsync(Categorymaster categorymaster)
        {
            var catdataedit = await _dbContext.categoryMS.FindAsync(categorymaster.Id);
            if (categorymaster != null)
            {
                catdataedit.CATName = categorymaster.CATName;
                catdataedit.CATDescription = categorymaster.CATDescription;
                _dbContext.categoryMS.Update(catdataedit);
               await _dbContext.SaveChangesAsync();
                return "success";

            }
            else
            {
                return "Not Success";
            }
        }

        public async Task<string> Deletecategory(int id)
        {

            if (id <= 0)
            {
                return "Invalid category ID";
            }

            var data = await _dbContext.categoryMS.FindAsync(id);
           
                if (data != null)
                {
                    _dbContext.categoryMS.Remove(data);
                   await _dbContext.SaveChangesAsync();
                    return "Remove Data";
                }
                else
                {
                    return "No Remove Data";
                }
          
            

        }


        private async Task<string> UploadFileAsync(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                return null;
            }

            var file = files.First();
            //image Uplod Section..
            var ext = Path.GetExtension(file.FileName);
            var filename = Guid.NewGuid().ToString() + ext;

            var path = _IhostingEnvironment.ContentRootPath;
            var upload = Path.Combine(path, "Uploadfile");

            if (!Directory.Exists(upload))
            {
                Directory.CreateDirectory(upload);
            }

            var filepath = Path.Combine(upload, filename);

            try
            {
                //save file in to server..
                using (var stream = new FileStream(filepath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                return filename;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public Task<string> categorycreateAsync(CategoryCreateDto categorymaster, IFormFile file)
        {
            throw new NotImplementedException();
        }
    }
}
