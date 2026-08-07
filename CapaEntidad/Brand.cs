using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }
        [Required] public string Name { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
