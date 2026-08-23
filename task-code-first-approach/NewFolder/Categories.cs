namespace task_code_first_approach.NewFolder
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public ICollection<BookCategory> BookCategories { get; set; }
    }
}
