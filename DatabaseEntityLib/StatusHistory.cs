using System.ComponentModel.DataAnnotations;

namespace DatabaseEntityLib;

public class StatusHistory
{
    [Key]
    public int Id { get; set; }

    public int IssueId { get; set; }

    public int StatusId { get; set; }

    public DateTime ChangedAt { get; set; }

    public Issue Issue { get; set; } = null!;

    public Status Status { get; set; } = null!;
}
