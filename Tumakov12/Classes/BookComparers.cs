namespace Tumakov12.Classes
{
    public static class BookComparers
    {
        public static int ByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title, StringComparison.Ordinal);
        }
        public static int ByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author, StringComparison.Ordinal);
        }
        public static int ByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher, StringComparison.Ordinal);
        }
    }
}
