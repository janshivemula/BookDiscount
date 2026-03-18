

namespace Book
{
    class Book
    {
        string title;
        string author;
        double price;
        bool IsBestSeller;

        public Book(string t, string a, double p, bool b)
        {
            title = t;
            author = a;
            price = p;
            IsBestSeller = b;
        }
         public double CalculateDiscountPrice()
        {
            double finalprice = price;

            if (IsBestSeller)
            {
                finalprice = finalprice - (price * 0.10);
            }
            if(price > 500)
            {
                finalprice = finalprice - (price * 0.05);
            }
            return finalprice;
        }
        public void Display()
        {
            Console.WriteLine("Title : " + title);
            Console.WriteLine("Author : " + author);
            Console.WriteLine("Original Price : " + price);
            Console.WriteLine("Final Price: " + CalculateDiscountPrice());

        }
    }
}
