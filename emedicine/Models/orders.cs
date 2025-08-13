namespace emedicine.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public users? User { get; set; }

        public string OrderNo { get; set; }
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; }
        public  DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
    }

}
