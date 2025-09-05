using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NuxibaAPI.Models
{
    [Table("ccUsers")]
    public class User
    {
        [Key]
        public int User_id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Login { get; set; } = null!;

        [MaxLength(100)]
        public string Nombres { get; set; } = "";

        [MaxLength(100)]
        public string ApellidoPaterno { get; set; } = "";

        [MaxLength(100)]
        public string ApellidoMaterno { get; set; } = "";

        [MaxLength(200)]
        public string Password { get; set; } = "";

        public int TipoUser_id { get; set; }

        public int Status { get; set; }

        public DateTime fCreate { get; set; }

        public int IDArea { get; set; }

        public DateTime? LastLoginAttempt { get; set; }
    }
}
