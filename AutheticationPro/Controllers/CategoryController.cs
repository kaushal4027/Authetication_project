using BusinessLayer;
using Databaselayer.Model;
using Databaselayer.Model.categoryDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutheticationPro.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryINF _categoryINF;
        public CategoryController(ICategoryINF categoryINF)
        {
            _categoryINF = categoryINF;
        }

        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {

            var data = await _categoryINF.categorylistAsync();

            return Ok(data);

        }

        [HttpPost]
        public async Task<IActionResult> CategoryCreate([FromForm] CategoryCreateDto categoryCreateDto)
        {
            var Catcretdata = await _categoryINF.categorycreateAsync(categoryCreateDto, categoryCreateDto.CATIamge);

            if (Catcretdata != null)
            {

                return Ok(new { message = Catcretdata });
            }
            else {
                return BadRequest(new { message = Catcretdata });
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> categoryget(int id)
        {
            var catget = await _categoryINF.categorygetidAsync(id);
            if (catget != null)
            {
                return Ok(catget);
            }
            else
            {
                return BadRequest(new { message ="Data Not Found"});
            }
            
        }


        [HttpPost]

        public async Task<IActionResult> Editcategory(Categorymaster categorymaster)
        {
            var data = await _categoryINF.categoryEditAsync(categorymaster);
            if (data != null)
            {
                return Ok(new { message = data });
            }
            else
            {
                return BadRequest(new {meassge=data });
            }
           
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletecategory(int id)
        {
            var data = await _categoryINF.Deletecategory(id);
            if (data != null)
            {
                return Ok(new { message= data });
            }
            else
            {
                return BadRequest(new {message=data });
            }
            
        }



    }
}
