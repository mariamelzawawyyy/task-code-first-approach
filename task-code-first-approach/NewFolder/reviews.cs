namespace task_code_first_approach.NewFolder
{
    public class Review
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public int BookId { get; set; }

        public Book Book { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public DateTime ReviewDate { get; set; }
    }
}