using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace EELiveChat.WEB.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    /// <summary>
    /// Alkalmazás felhasználó
    /// </summary>
    public class ApplicationUser : IdentityUser
    {

        /// <summary>
        /// Felhasználó identitás generálása
        /// </summary>
        /// <param name="manager">Felhasználó kezelő</param>
        public Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            return manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
        }
    }

    /// <summary>
    /// Alkalmazás context
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

        /// <summary>
        /// Konstruktor
        /// </summary>
        public ApplicationDbContext() : base("EELiveChatDB", false)
        {
        }

        /// <summary>
        /// Alkalmazás context létehozása
        /// </summary>
        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}
