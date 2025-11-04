using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04.Sorted__Dictionary
{
    internal class StringDecComparer : IComparer<string>
    {
        public int Compare(string? str01, string? str02)
        {
            if (str02 is null && str02 is null) return 0;
            return string.Compare(str02, str01);
        }
    }
}
