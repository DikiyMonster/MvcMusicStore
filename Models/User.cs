using Microsoft.AspNetCore.Identity;

namespace MvcMusicStore.Models
{
    public class User : IdentityUser
    {
        public int Year { get; set; }
    }
}
