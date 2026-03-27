namespace APBD_Cw2_s29985.Models;

public class Employee : User
{
    public Employee(string firstName, string lastName)
        : base(firstName, lastName) { }

    public override int MaxLoans => 5;
}
