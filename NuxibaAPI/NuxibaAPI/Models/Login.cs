using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NuxibaAPI.Models
{
    [Table("ccloglogin")]
    public class Login
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int User_id { get; set; }

        [Required]
        public int Extension { get; set; }

        [Required]
        public int TipoMov { get; set; }

        [Required]
        public DateTime Fecha { get; set; }
    }
}
