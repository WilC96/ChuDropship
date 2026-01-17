namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class DespatchLineDto
{
    public DespatchLine? DespatchLine { get; set; }

#nullable enable
    public Product? Product { get; set; }

    public bool Show { get; set; } = true;
}
