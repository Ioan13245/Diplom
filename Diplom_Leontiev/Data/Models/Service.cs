namespace Diplom_Leontiev.Data.Models;

public class Service
{
    public int ID { get; set; }
    public string ServiceType { get; set; }
    public DateTime DateService { get; set; }
    public double FinalCost { get; set; }
    public List<string>? Materials { get; set; }
    public List<Storage>? Storages { get; set; }
    public Storage? Storage { get; set; }
    public int ClientID { get; set; }
    public Client? Client { get; set; }
    public int MasterID { get; set; }
    public Workers? Master { get; set; }
    public string MaterialNames => GetMaterialNames();
    private string GetMaterialNames()
    {
        if (Materials == null || Materials.Count == 0)
        {
            return "Нет материалов"; // Возвращаем сообщение, если список пустой
        }
        return string.Join(", ", Materials); // Объединяем названия материалов в строку
    }
}