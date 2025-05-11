namespace Diplom_Leontiev.Data.Models;

public class Storage
{
    public int ID { get; set; }
    public string? NameMaterials { get; set; }
    public DateTime TimeOfReceipt { get; set; }
    string TypeMaterial { get; set; }
    public double Cost { get; set; }
    public bool StateOfWear {  get; set; }
    public bool StateOfSale { get; set; }
    public int ProviderID { get; set; }
    public Provider? Provider { get; set; }
}
