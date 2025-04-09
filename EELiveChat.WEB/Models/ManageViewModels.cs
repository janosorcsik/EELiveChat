using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;

namespace EELiveChat.WEB.Models
{
    /// <summary>
    /// Index viewmodel
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>
        /// Van-e jelszava
        /// </summary>
        public bool HasPassword { get; set; }

        /// <summary>
        /// Bejelentkezések
        /// </summary>
        public IList<UserLoginInfo> Logins { get; set; }

        /// <summary>
        /// Telefonszám
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Kétfaktoros-e
        /// </summary>
        public bool TwoFactor { get; set; }

        /// <summary>
        /// Bőngésző emlékezik-e
        /// </summary>
        public bool BrowserRemembered { get; set; }
    }

    /// <summary>
    /// Bejelentkezés kezelő viewmodel
    /// </summary>
    public class ManageLoginsViewModel
    {
        /// <summary>
        /// Jelenlegi bejelentkezések
        /// </summary>
        public IList<UserLoginInfo> CurrentLogins { get; set; }

        /// <summary>
        /// Egyéb bejelentkezések
        /// </summary>
        public IList<AuthenticationDescription> OtherLogins { get; set; }
    }

    /// <summary>
    /// Factor viewmodel
    /// </summary>
    public class FactorViewModel
    {
        /// <summary>
        /// Purpose
        /// </summary>
        public string Purpose { get; set; }
    }

    /// <summary>
    /// Jelszó beállítása viewmodel
    /// </summary>
    public class SetPasswordViewModel
    {
        /// <summary>
        /// Új jelszó
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        /// <summary>
        /// Jelszó ellenőrző
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    /// <summary>
    /// Jelszó módosítása viewmodel
    /// </summary>
    public class ChangePasswordViewModel
    {
        /// <summary>
        /// Régi jelszó
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        /// <summary>
        /// Új jelszó
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        /// <summary>
        /// Jelszó ellenőrző
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    /// <summary>
    /// Telefonszám hozzáadása viewmodel
    /// </summary>
    public class AddPhoneNumberViewModel
    {
        /// <summary>
        /// Telefonszám
        /// </summary>
        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string Number { get; set; }
    }

    /// <summary>
    /// Telefonszám ellenőrzése viewmodel
    /// </summary>
    public class VerifyPhoneNumberViewModel
    {
        /// <summary>
        /// Kód
        /// </summary>
        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }

        /// <summary>
        /// Telefonszám
        /// </summary>
        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
    }

    /// <summary>
    /// Kétfaktoros hitelesítés konfigurálása viewmodel
    /// </summary>
    public class ConfigureTwoFactorViewModel
    {
        /// <summary>
        /// Kiválasztott provider
        /// </summary>
        public string SelectedProvider { get; set; }

        /// <summary>
        /// Providerek
        /// </summary>
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
    }
}
