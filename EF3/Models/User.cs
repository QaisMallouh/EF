using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3.Models
{
    internal class User
    {
        public int Id { get; set; }
        [Column(TypeName ="varchar(100)")]
        public string Name { get; set; }
        [Precision(6,2)]
        public decimal Price { get; set; }
    }
}
