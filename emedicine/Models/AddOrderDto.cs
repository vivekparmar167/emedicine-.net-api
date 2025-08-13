namespace emedicine.Models
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }
        public string OrderNo { get; set; }
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; }
    }

}
