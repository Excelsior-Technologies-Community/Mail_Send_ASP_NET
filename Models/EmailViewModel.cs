using System.ComponentModel.DataAnnotations;

namespace Mail_Send_ASP_NET.Models
{
    public class EmailViewModel
    {
        [Required, EmailAddress]
        public string ToEmail { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Description {  get; set; }
    }
}
