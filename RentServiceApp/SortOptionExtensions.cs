using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentServiceApp
{
    public static class SortOptionExtensions
    {
        public static string ToDisplayName(this SortOption option)
        {
            return option switch
            {
                SortOption.ByAmountDesc => "По наличию ↑",
                SortOption.ByAmountAsc => "По наличию ↓",
                _ => ""
            };
        }
    }
}
