namespace task_code_first_approach.NewFolder
{
    public class BookCategory
    {
        public int BookId { get; set; }
        public int CategoryId { get; set; }

        public Book Book { get; set; }

        public Category Category { get; set; }
    }
}
