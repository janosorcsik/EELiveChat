using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EELiveChat.WEB.Models
{
    /// <summary>
    /// Külső bejelentkezést engedélyező viewmodel
    /// </summary>
    public class ExternalLoginConfirmationViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    /// <summary>
    /// Külső bejelentkezés viewmodel
    /// </summary>
    public class ExternalLoginListViewModel
    {
        /// <summary>
        /// Visszatérési url
        /// </summary>
        public string ReturnUrl { get; set; }
    }

    /// <summary>
    /// Kód elküldő viewmodel
    /// </summary>
    public class SendCodeViewModel
    {
        /// <summary>
        /// Kiválasztott provider
        /// </summary>
        public string SelectedProvider { get; set; }

        /// <summary>
        /// PRoviderek
        /// </summary>
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }

        /// <summary>
        /// Visszatérési url
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Emlékezik-e
        /// </summary>
        public bool RememberMe { get; set; }
    }

    /// <summary>
    /// Kód ellenőrző viewmodel
    /// </summary>
    public class VerifyCodeViewModel
    {
        /// <summary>
        /// Provider
        /// </summary>
        [Required]
        public string Provider { get; set; }

        /// <summary>
        /// Kód
        /// </summary>
        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }


        /// <summary>
        /// Visszatérési url
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Bőngésző emlékezik-e
        /// </summary>
        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        /// <summary>
        /// Emlékezik-e
        /// </summary>
        public bool RememberMe { get; set; }
    }

    /// <summary>
    /// Elfelejtett viewmodel
    /// </summary>
    public class ForgotViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    /// <summary>
    /// Bejelentkezés viewmodel
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Jelszó
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        /// <summary>
        /// Emlékezzen-e
        /// </summary>
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    /// <summary>
    /// Regisztrálás viewmodel
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        /// <summary>
        /// Jelszó
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        /// <summary>
        /// Jelszó ellenőrző
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    /// <summary>
    /// Jelszó visszaállító viewmodel
    /// </summary>
    public class ResetPasswordViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        /// <summary>
        /// Jelszó
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        /// <summary>
        /// Jelszó ellenőrző
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Kód
        /// </summary>
        public string Code { get; set; }
    }

    /// <summary>
    /// Elfelejtett jelszó viewmodel
    /// </summary>
    public class ForgotPasswordViewModel
    {
        /// <summary>
        /// Email
        /// </summary>
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
