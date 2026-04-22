using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("stylist")]
public class Stylist
{
    [Key]
    public int id { get; set; }
    public string nama { get; set; } = string.Empty;
    public string keahlian { get; set; } = string.Empty;
}