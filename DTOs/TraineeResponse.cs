using System.ComponentModel.DataAnnotations;

using TrainingDirectory.Api.Enums;
namespace TrainingDirectory.Api.DTO;

public class TraineeResponse
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;

    [Required]
    public string TechStack { get; set; } = null!;

    [Required]
    public GlobalEnums.TraineeStatus Status { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedDate { get; set; }

}