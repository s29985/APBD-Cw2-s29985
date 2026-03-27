using APBD_Cw2_s29985.Models;
using System.Linq;

namespace APBD_Cw2_s29985.Services;

public class RentalService
{
    private List<Equipment> _equipment = new();
    private List<User> _users = new();
    private List<Loan> _loans = new();


    public void AddEquipment(Equipment equipment)
    {
        _equipment.Add(equipment);
    }

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public IEnumerable<Equipment> GetAllEquipment()
    {
        return _equipment;
    }

    public IEnumerable<Equipment> GetAvailableEquipment()
    {
        return _equipment.Where(e => e.IsAvailable);
    }


    public void RentEquipment(int userId, int equipmentId)
    {
    var user = _users.FirstOrDefault(u => u.Id == userId);
    var equipment = _equipment.FirstOrDefault(e => e.Id == equipmentId);

    if (user == null || equipment == null)
        throw new Exception("User or equipment not found");

    if (!equipment.IsAvailable)
        throw new Exception("Equipment not available");

    var activeLoans = _loans.Count(l => l.UserId == userId && l.ReturnDate == null);

    int maxLoans = user is Student ? 2 : 5;

    if (activeLoans >= maxLoans)
        throw new Exception("User reached max loans limit");

    equipment.IsAvailable = false;

    _loans.Add(new Loan
    {
        UserId = userId,
        EquipmentId = equipmentId,
        StartDate = DateTime.Now,
        EndDate = DateTime.Now.AddDays(7)
    });
}


    public void ReturnEquipment(int equipmentId)
    {
    var loan = _loans.FirstOrDefault(l => l.EquipmentId == equipmentId && l.ReturnDate == null);

    if (loan == null)
        throw new Exception("Loan not found");

    loan.ReturnDate = DateTime.Now;

    var equipment = _equipment.First(e => e.Id == equipmentId);
    equipment.IsAvailable = true;

    var penalty = loan.CalculatePenalty();

    if (penalty > 0)
    {
        Console.WriteLine($"Penalty: {penalty}");
    }
    }


   
    public List<Loan> GetUserActiveLoans(int userId)
    {
        return _loans
        .Where(l => l.UserId == userId && l.ReturnDate == null)
        .ToList();
    }


    public List<Loan> GetOverdueLoans()
    {   
        return _loans
        .Where(l => l.ReturnDate == null && l.EndDate < DateTime.Now)
        .ToList();
    }


    public void MarkEquipmentUnavailable(int equipmentId)
    {
    var equipment = _equipment.FirstOrDefault(e => e.Id == equipmentId);

    if (equipment == null)
        throw new Exception("Equipment not found");

    equipment.IsAvailable = false;
    }


    public void GenerateReport()
    {
        Console.WriteLine("\n--- REPORT ---");

        Console.WriteLine($"Total equipment: {_equipment.Count}");
        Console.WriteLine($"Available: {_equipment.Count(e => e.IsAvailable)}");
        Console.WriteLine($"Rented: {_equipment.Count(e => !e.IsAvailable)}");

        Console.WriteLine($"Active loans: {_loans.Count(l => l.ReturnDate == null)}");
        Console.WriteLine($"Overdue loans: {GetOverdueLoans().Count}");
    }

}

