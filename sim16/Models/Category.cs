using sim16.Models.Common;

namespace sim16.Models;

public class Category : BaseEntity 
{
    public string Name { get; set; } = null!;
    public ICollection<Trainer> Trainers { get; set; } = [];
}

