namespace lab1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("The Great Gatsby", 29.99m, 10, "F. Scott Fitzgerald");
            Magazine magazine = new Magazine("National Geographic", 5.99m, 20, 15, 42);
            book.SellCopy();
            book.OrderCopies(5);
            Console.WriteLine(book.ToString());
            magazine.SellCopy();
            magazine.AdjustQty(10);
            magazine.RecNewIssue();
            Console.WriteLine(magazine.ToString());
        }
    }
}
