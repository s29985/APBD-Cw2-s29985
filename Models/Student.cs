namespace APBD_Cw2_s29985.Models;

public class Student : User
{
    public Student(string firstName, string lastName)
        : base(firstName, lastName) { }

    public override int MaxLoans => 2;
}
