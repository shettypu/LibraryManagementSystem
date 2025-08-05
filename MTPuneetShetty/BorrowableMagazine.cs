using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPuneetShetty
{
    internal class BorrowableMagazine : Magazine, IBorrowable
    {
        public bool IsBorrowed { get; set; }

        public void BorrowItem()
        {
            IsBorrowed = true;
        }

        public void ReturnItem()
        {
            IsBorrowed = false;
        }

        public override string ToString()
        {
            return GetDetails();
        }
    }
}
