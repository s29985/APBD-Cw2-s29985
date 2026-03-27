namespace APBD_Cw2_s29985.Models;

public class Loan
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public int UserId { get; set; }

    public DateTime LoanDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
