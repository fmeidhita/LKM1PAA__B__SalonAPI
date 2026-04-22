using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonAPI.Models
{
    [Table("users")]
    public class Users
    {
        [Key]
        public int id { get; set; }

        public string nama { get; set; } = string.Empty;
        public string no_hp { get; set; } = string.Empty;

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        public DateTime? deleted_at { get; set; }
    }
}