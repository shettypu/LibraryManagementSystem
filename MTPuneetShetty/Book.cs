using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPuneetShetty
{
    internal class Book : LibraryItem
    {
        public int Pages { get; set; }

        public override string GetDetails()
        {
            return $"{Title} by {Author}, {Year} (ISBN: {ISBN}), Pages: {Pages}";
        }
    }
}
