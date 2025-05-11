using System.ComponentModel.DataAnnotations.Schema;

namespace Diplom_Leontiev.Data.Models;

public class Kvalification
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int KvalificationId { get; set; } 
    public string KvalificationName { get; set; }
}
