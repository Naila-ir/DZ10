namespace Tumakov12.Classes
{
    public class BookShelf
    {
        private readonly Book[] _books;
        public delegate int BookComparer(Book a, Book b);
        public BookShelf(Book[] books)
        {
            _books = books;
        }
        public void Sort(BookComparer comparer)
        {
            var comparison = new Comparison<Book>(comparer);
            Array.Sort(_books, comparison);
        }
        public void Print()
        {
            foreach (var book in _books)
            {
                Console.WriteLine(book);
            }
        }
    }
}
