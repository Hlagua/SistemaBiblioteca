namespace LibraryCore.Models
{
    public class Book
    {
        public string Code { get; }
        public string Title { get; }
        public string Author { get; }
        public int Stock { get; private set; }

        public Book(string code, string title, string author, int stock)
        {
            Code = code;
            Title = title;
            Author = author;
            Stock = stock;
        }

        public void DecreaseStock() => Stock--;
        public void IncreaseStock() => Stock++;

        

    }
}
