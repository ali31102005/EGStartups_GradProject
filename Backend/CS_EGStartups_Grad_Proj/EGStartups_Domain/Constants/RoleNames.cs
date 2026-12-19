using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Domain.Constants
{
    public class RoleNames
    {
        public const string Customer = "Customer";
        public const string BrandOwner = "BrandOwner";

        public static readonly string[] All =
        [
            Customer,
            BrandOwner
        ];
    }
}
