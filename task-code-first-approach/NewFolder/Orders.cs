namespace task_code_first_approach.NewFolder
{
    public class Order 
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }



    }
}
