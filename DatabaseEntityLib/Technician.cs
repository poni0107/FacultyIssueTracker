using System.ComponentModel.DataAnnotations;

namespace DatabaseEntityLib;

public class Technician
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Specialization { get; set; } = string.Empty;

    public ICollection<IssueTechnician> IssueTechnicians { get; set; } = new List<IssueTechnician>();
}
