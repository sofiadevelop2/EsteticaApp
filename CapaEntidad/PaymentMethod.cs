using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class PaymentMethod { [Key] public int MethodId { get; set; } public string Name { get; set; } }
}
