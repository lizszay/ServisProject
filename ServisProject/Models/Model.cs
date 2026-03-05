namespace ServisProject.Models;

public partial class Model
{
    public int Id { get; set; }

    public string ModelName { get; set; } = null!;

    public int MaxSpeed { get; set; }

    public int Bac { get; set; }

    public int Energy { get; set; }

    public int Weiht { get; set; }

    public int Price { get; set; }
}
