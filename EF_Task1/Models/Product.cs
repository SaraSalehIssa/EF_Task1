using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Task1.Models
{
    internal class Product
    {
        public int Id { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public int? Rate { get; set; }

    }
}
