using APBD_Cw2_s29985.Models;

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

        if (user == null)
            throw new Exception("User not found");

        if (equipment == null)
            throw new Exception("Equipment not found");

        if (!equipment.IsAvailable)
            throw new Exception("Equipment is not available");

        var activeLoans = _loans.Count(l => l.UserId == userId && l.ReturnDate == null);

        if (activeLoans >= user.MaxLoans)
            throw new Exception("User reached max loans limit");

        equipment.IsAvailable = false;

        var loan = new Loan
        {
            Id = _loans.Count + 1,
            EquipmentId = equipmentId,
            UserId = userId,
            LoanDate = DateTime.Now
        };

        _loans.Add(loan);
    }

    public void ReturnEquipment(int equipmentId)
    {
        var loan = _loans.FirstOrDefault(l => l.EquipmentId == equipmentId && l.ReturnDate == null);

        if (loan == null)
            throw new Exception("Loan not found");

        var equipment = _equipment.First(e => e.Id == equipmentId);

        equipment.IsAvailable = true;
        loan.ReturnDate = DateTime.Now;
    }
}
