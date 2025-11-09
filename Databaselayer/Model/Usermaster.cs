using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Databaselayer.Model
{
    [Table("UserMs")]
    public  class Usermaster
    {
        [Key]
        public int Id { get; set; }
        public string USERName { get; set; }
        public string USERPassword { get; set; }
        public string USEREmail { get; set; }
        public string IsActive { get; set; }

    }

   
}
