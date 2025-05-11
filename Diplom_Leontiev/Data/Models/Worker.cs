namespace Diplom_Leontiev.Data.Models;

public class Workers
{
    public int ID { get; set; }
    public string Name { get; set; }
    public bool Gender { get; set; }
    public int Age { get; set; }
    public DateTime DateOfBirth { get; set; }
    public bool PresenceOfChildren { get; set; }
    public int LevelKvalification { get; set; }
    public string? PhoneNumber { get; set; }
    public int KvalificationID { get; set; }
    public Kvalification? Kvalification { get; set; }
}
