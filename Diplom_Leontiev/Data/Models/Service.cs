namespace Diplom_Leontiev.Data.Models;

public class Service
{
    public int ID { get; set; }
    public string ServiceType { get; set; }
    public DateTime DateService { get; set; }
    public double FinalCost { get; set; }
    public List<Storage>? Materials { get; set; }
    public Storage? Storage { get; set; }
    public int ClientID { get; set; }
    public Client? Client { get; set; }
    public int MasterID { get; set; }
    public Workers? Master { get; set; } 
}
