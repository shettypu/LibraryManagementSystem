using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPuneetShetty
{
    internal interface IBorrowable
    {
        bool IsBorrowed { get; set; }
        void BorrowItem();
        void ReturnItem();
    }
}
