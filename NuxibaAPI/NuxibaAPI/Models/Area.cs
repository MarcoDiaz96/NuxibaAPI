using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NuxibaAPI.Models
{
    [Table("ccRIACat_Areas")]
    public class Area
    {
        [Key]
        public int IDArea { get; set; }

        [MaxLength(200)]
        public string AreaName { get; set; } = "";

        public int StatusArea { get; set; }

        public DateTime CreateDate { get; set; }
    }
}
