namespace Diplom_Leontiev.Data.Models;

public class Tires // Шины
{
    public int Id { get; set; }
    public string NameModel { get; set; }
    public double ProfileWidth {  get; set; }
    public double ProfileHeight { get; set; }
    public double LoadIndex { get; set; }
    public double SpeedIndex { get; set; }
    public string Seasonality {  get; set; }
}
