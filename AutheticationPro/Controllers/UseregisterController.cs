using BusinessLayer;
using Databaselayer.Model;
using Databaselayer.Model.UserDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutheticationPro.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class UseregisterController : ControllerBase
    {
        private readonly IUserINF _userINF;
        
        public UseregisterController(IUserINF userINF) 
        {
            _userINF = userINF;
        }
        [HttpGet]
        public async Task<IActionResult> Userlgetlist()
        {
            var data = await _userINF.UserlList();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> createUser(Usermaster usermaster)
        {
            try
            {
                var data = await _userINF.UserCreate(usermaster);

                if (data != null)
                {
                    return Ok(new { sucees = true, meassage = data });
                }
                else {
                    return BadRequest(new {success=false, meassage = data });
                   
                }
               
            }
            catch (Exception ex) 
            {
                return BadRequest("Data Not Create");
            }


        }

        [HttpPost]
        public async Task<IActionResult> Login(UserDTO userDTO)
        {
            try
            {
                var logindata = await _userINF.LoginUsers(userDTO);

                if (logindata != null)
                {
                    return Ok(new { message = logindata });
                }
                else
                {
                    return BadRequest(new { message = logindata });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex });
            }

        }
    }
}
