namespace Diplom_Leontiev.Data.Models
{
    public class Storage
    {
        public int ID { get; set; }
        public string? NameMaterials { get; set; }
        public DateTime TimeOfReceipt { get; set; }
        public string? TypeMaterial { get; set; }
        public double Cost { get; set; }
        public bool StateOfSale { get; set; } = false;
        public int ProviderID { get; set; }
        public Provider? Provider { get; set; }
    }
}