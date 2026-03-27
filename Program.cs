using APBD_Cw2_s29985.Models;
using APBD_Cw2_s29985.Services;

var service = new RentalService();

var student = new Student("Jan", "Kowalski");
var laptop = new Laptop("Dell", "i7");

service.AddUser(student);
service.AddEquipment(laptop);

service.RentEquipment(student.Id, laptop.Id);
Console.WriteLine("Equipment rented!");

service.ReturnEquipment(laptop.Id);
Console.WriteLine("Equipment returned!");
