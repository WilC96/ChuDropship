namespace ChuDropship.GoodsIn.BL;

public class EmailerConfig
{
    public IEnumerable<string>? EmailTo { get; set; }
    public IEnumerable<string>? CC { get; set; }
}
