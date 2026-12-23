using System.ComponentModel.DataAnnotations;

namespace DatabaseEntityLib;

public class Status
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Issue> Issues { get; set; } = new List<Issue>();

    public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
