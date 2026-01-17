using System;
using System.Text.Json.Serialization;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class DespatchLine
{
    public int? Id { get; set; }
    public int? BranchGoodsInHeaderId { get; set; }
    public string? ProductId { get; set; }
    public int? QtyDelivered { get; set; }

    private int? _qtyConfirmed;
    public int? QtyConfirmed
    {
        get => _qtyConfirmed;
        set
        {
            if (value.HasValue)
            {
                if (value < 0)
                {
                    _qtyConfirmed = 0;
                }
                //else if (value > 50)
                //{
                //    _qtyConfirmed = 50;
                //}
                else
                {
                    _qtyConfirmed = value;
                }
            }
            else
            {
                _qtyConfirmed = null;
            }
        }
    }

    public int? PickLineId { get; set; }

    [JsonIgnore]
    public List<DespatchLine>? SplitDespatchLines { get; set; }
}