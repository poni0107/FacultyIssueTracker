using System.ComponentModel.DataAnnotations;

namespace DatabaseEntityLib;

public class Location
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Building { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string RoomNumber { get; set; } = string.Empty;

    public ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
