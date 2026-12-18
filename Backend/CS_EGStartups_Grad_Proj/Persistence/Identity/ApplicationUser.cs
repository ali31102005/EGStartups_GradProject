using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Persistence.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        //public DateTimeOffset? RegisteredAt { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
    }

    public enum Gender
    {
        Male = 1,
        Female = 2
    }
}
