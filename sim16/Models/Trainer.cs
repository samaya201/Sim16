using System.ComponentModel;
using sim16.Models.Common;

namespace sim16.Models;

public class Trainer:BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category category { get; set; } = null!;

}

