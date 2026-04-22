using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SalonAPI.Models
{
    [Table("booking")]
    public class Booking
    {
        [Key]
        public int id { get; set; }

        public DateTime tanggal { get; set; }
        public TimeSpan jam { get; set; }

        public int user_id { get; set; }
        public int stylist_id { get; set; }

        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        [ForeignKey("user_id")]
        [JsonIgnore]
        public Users? User { get; set; }

        [ForeignKey("stylist_id")]
        [JsonIgnore]
        public Stylist? Stylist { get; set; }
    }
}