namespace Diplom_Leontiev.Data.Models;

public class Client
{
    public int ID { get; set; }
    public string Name { get; set; }
    public int? Age { get; set; }
    public bool Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
}
