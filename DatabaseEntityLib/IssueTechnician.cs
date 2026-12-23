namespace DatabaseEntityLib;

public class IssueTechnician
{
    public int IssueId { get; set; }

    public int TechnicianId { get; set; }

    public DateTime AssignedAt { get; set; }

    public Issue Issue { get; set; } = null!;

    public Technician Technician { get; set; } = null!;
}
