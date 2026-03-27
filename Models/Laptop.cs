namespace APBD_Cw2_s29985.Models;

public class Laptop : Equipment
{
    public string Processor { get; set; }

    public Laptop(string name, string processor) : base(name)
    {
        Processor = processor;
    }
}
