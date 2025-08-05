using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTPuneetShetty
{
    internal class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public override string GetDetails()
        {
            return $"{Title} by {Author}, {Year} (ISBN: {ISBN}), Issue No: {IssueNumber}";
        }
    }
}
