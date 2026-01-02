using System.ComponentModel.DataAnnotations;

namespace EMPCRUD.MODEL
{
    public class employee
    {
        [Key]
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public double salary { get; set; }
    }
}
