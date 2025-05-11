using System.Numerics;

namespace Diplom_Leontiev.Data.Models;

public class Wheels
{
    public int ID { get; set; }
    public string Name { get; set; }
    public double RimWidth { get; set; }
    public double RimDiameter { get; set; }
    public double DiameterCH { get; set; }
    public double MaximumLoad { get; set; }
    public double XFactorParameter { get; set; }
}
