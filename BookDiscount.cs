


using System;
using System.Collections.Generic;
using System.Text;

namespace Book
{
    internal class BookDiscount
    {
        static void Main(string[] args)
        {
            Book b = new Book("Ramayanam", "Valmiki Maharshi", 1810, true);
            Book b1 = new Book("Mahabharatham", "Vinayaka", 450, false);

            b.Display();
            b1.Display();
        }
    }
}
