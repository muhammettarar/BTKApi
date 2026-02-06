using ProductApp.Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace ProductApp.Data
{
    public static class ApplicationContext
    {
        public static List<BookModel> Books = new List<BookModel>();
        static ApplicationContext()
        {
            Books = new List<BookModel>()
            {
                new BookModel(){BookId=1,BookName="Hacıvat Karagöz",BookPrice=50},
                new BookModel(){BookId=2,BookName="Uçan Kuş",BookPrice=100},
            };
        }
    }
}