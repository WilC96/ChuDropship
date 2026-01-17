namespace ChuDropship.GoodsIn.BL;

public class DeliveryCheckerConfig
{
    public int? MinLinesForAutoPopulate { get; set; }
    public IEnumerable<string>? EmailTo { get; set; }
    public IEnumerable<string>? CC { get; set; }
}
