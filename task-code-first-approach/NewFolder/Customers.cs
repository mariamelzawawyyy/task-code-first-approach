using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace task_code_first_approach.NewFolder
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime SignupDate { get; set; }

        public ShippingAddress ShippingAddress { get; set; }

        public ICollection<Order> Orders { get; set; }

        public ICollection<Review> Reviews { get; set; }
    }
}