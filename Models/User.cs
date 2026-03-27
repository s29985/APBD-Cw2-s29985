namespace APBD_Cw2_s29985.Models;

public abstract class User
{
    private static int _idCounter = 1;

    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public abstract int MaxLoans { get; }

    protected User(string firstName, string lastName)
    {
        Id = _idCounter++;
        FirstName = firstName;
        LastName = lastName;
    }
}
