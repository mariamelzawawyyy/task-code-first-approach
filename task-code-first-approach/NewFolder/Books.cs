namespace task_code_first_approach.NewFolder
{
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; }

        public string ISBN { get; set; }

        public decimal Price { get; set; }

        public DateTime PublicationDate { get; set; }

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }

        public BookDetail BookDetail { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }

        public ICollection<Review> Reviews { get; set; }

        public ICollection<BookCategory> BookCategories { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; }
    }
}