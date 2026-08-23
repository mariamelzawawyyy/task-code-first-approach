namespace task_code_first_approach.NewFolder
{
    public class Publisher
    {
        public int PublisherId { get; set; }

        public string PublisherName { get; set; }

        public string Country { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
