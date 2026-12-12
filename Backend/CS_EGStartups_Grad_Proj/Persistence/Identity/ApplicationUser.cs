using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Persistence.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public DateTimeOffset? RegisteredAt { get; set; }
    }

}
