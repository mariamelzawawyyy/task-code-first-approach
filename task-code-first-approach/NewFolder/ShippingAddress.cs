namespace task_code_first_approach.NewFolder
{
    public class ShippingAddress
    {
        public int CustomerId { get; set; }

        public string AddressLine { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }

        public Customer Customer { get; set; }
    }
}