namespace APBD_Cw2_s29985.Models;

public class Loan
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public int UserId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public decimal CalculatePenalty()
    {
        if (ReturnDate == null || ReturnDate <= EndDate)
            return 0;

        var daysLate = (ReturnDate.Value - EndDate).Days;
        return daysLate * 10;
    }
}
