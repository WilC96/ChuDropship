using System;

namespace ChuDropship.GoodsIn.Entities;

public class Product
{
    public string? SKU_ID { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public string? StyleCode { get; set; }
    public string? ColourCode { get; set; }
    public string? SizeCode { get; set; }
    public string? StyleText { get; set; }
    public string? ColourText { get; set; }
    public string? SizeText { get; set; }
    public double? Price { get; set; }
    public string? Type { get; set; }
    public string? Gender { get; set; }
    public string? Season { get; set; }
    public double? Cost { get; set; }


    public string ProductName { get => $"{StyleText} - {ColourText} - {SizeText}"; }
}