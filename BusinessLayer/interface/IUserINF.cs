using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Databaselayer.Model;
using Databaselayer.Model.UserDto;

namespace BusinessLayer
{
    public interface IUserINF
    {
        Task<IEnumerable<Usermaster>> UserlList();

        Task<string> UserCreate(Usermaster usermaster);

        Task<string> LoginUsers(UserDTO UserloginDto);



    }
}
