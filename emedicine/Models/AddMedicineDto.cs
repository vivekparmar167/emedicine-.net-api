namespace emedicine.Models
{
    public class CreateMedicineDto
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpDate { get; set; }
        public IFormFile ImageUrl { get; set; }
        public string Status { get; set; }
        
    }   
}
