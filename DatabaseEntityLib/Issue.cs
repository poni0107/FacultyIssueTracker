using System.ComponentModel.DataAnnotations;

namespace DatabaseEntityLib;

public class Issue
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int CategoryId { get; set; }

    public int LocationId { get; set; }

    public int StatusId { get; set; }

    public int UserId { get; set; }

    public Category Category { get; set; } = null!;

    public Location Location { get; set; } = null!;

    public Status Status { get; set; } = null!;

    public User User { get; set; } = null!;

    public ICollection<IssueTechnician> IssueTechnicians { get; set; } = new List<IssueTechnician>();

    public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
