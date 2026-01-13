using System.ComponentModel.DataAnnotations;

namespace sim16.ViewModels.TrainerViewModels;

public class TrainerUpdateVM
{
    [Required]
    public int Id { get; set; }
    [Required, MaxLength(256)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(1024)]
    public string Description { get; set; } = string.Empty;
    [Required]
    public IFormFile? Image { get; set; } = null!;
    [Required]
    public int CategoryId { get; set; }
}
