using APBD_Cw2_s29985.Models;
using APBD_Cw2_s29985.Services;

var service = new RentalService();


var student = new Student("Jan", "Kowalski");
var employee = new Employee("Anna", "Nowak");

var laptop = new Laptop("Dell", "i7");
var camera = new Camera("Canon", 24, true);
var projector = new Projector("Epson", 3000, true);

service.AddUser(student);
service.AddUser(employee);

service.AddEquipment(laptop);
service.AddEquipment(camera);
service.AddEquipment(projector);


Console.WriteLine("All equipment:");
foreach (var e in service.GetAllEquipment())
{
    Console.WriteLine($"{e.Id} - {e.Name} - Available: {e.IsAvailable}");
}


service.RentEquipment(student.Id, laptop.Id);
Console.WriteLine("\nStudent rented laptop");


Console.WriteLine("\nAvailable equipment:");
foreach (var e in service.GetAvailableEquipment())
{
    Console.WriteLine($"{e.Name}");
}


try
{
    service.RentEquipment(student.Id, camera.Id);
    service.RentEquipment(student.Id, projector.Id);
}
catch (Exception ex)
{
    Console.WriteLine($"\nError: {ex.Message}");
}


service.ReturnEquipment(laptop.Id);
Console.WriteLine("\nLaptop returned");


var loan = service.GetUserActiveLoans(student.Id).FirstOrDefault();
if (loan != null)
{
    loan.EndDate = DateTime.Now.AddDays(-3);
}

service.ReturnEquipment(camera.Id);


service.GenerateReport();

