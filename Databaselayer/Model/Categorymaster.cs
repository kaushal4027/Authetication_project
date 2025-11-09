using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Databaselayer.Model
{
    [Table("CategoryMs")]
    public  class Categorymaster
    {
        [Key]
        public int Id { get; set; }

        public string CATName { get; set; }
        
        public string CATDescription { get; set; }

        public string CATIamge { get; set; }
        

    }
}
