namespace APBD_Cw2_s29985.Models;

public abstract class Equipment
{
    private static int _idCounter = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsAvailable { get; set; } = true;

    protected Equipment(string name)
    {
        Id = _idCounter++;
        Name = name;
    }



}
