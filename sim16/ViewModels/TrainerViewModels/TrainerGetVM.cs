namespace sim16.ViewModels.TrainerViewModels;

public class TrainerGetVM
{
    public int  Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
}
