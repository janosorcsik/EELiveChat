using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EELiveChat.CodeFirstDB
{
    /// <summary>
    /// Üzenetek tábla definiciója
    /// </summary>
    [Table("Messages")]
    public class Message
    {
        /// <summary>
        /// Automatikusan generált táblabejegyzés azonosító
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        /// <summary>
        /// Ügyfél azonosítója
        /// </summary>
        public Guid CustomerIdentifier { get; set; }

        /// <summary>
        /// Üzenet elküldésének dátuma
        /// </summary>
        public DateTime SentDate { get; set; }

        /// <summary>
        /// Üzenet szövege
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Az üzenetet látták-e
        /// </summary>
        public bool HaveSeen { get; set; }

        /// <summary>
        /// Az üzenetet operátor küldte-e
        /// </summary>
        public bool IsOperatorMessage { get; set; }
    }
}
