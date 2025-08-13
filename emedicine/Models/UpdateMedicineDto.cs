using Microsoft.AspNetCore.Http;
using System;
namespace emedicine.Models
{
    public class UpdateMedicineDto
    {
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpDate { get; set; }
        public IFormFile? Image { get; set; }
    }

}
