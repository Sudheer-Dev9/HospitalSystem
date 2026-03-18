using HospitalSystem.Models;
using HospitalSystem.Services;

static void PrintResult(PatientMovementResult result)
{
    var prefix = result.Success ? "[OK]  " : "[FAIL]";
    Console.WriteLine($"  {prefix} {result.Message}");
}

static void PrintReport(AdmissionsService service)
{
    Console.WriteLine();
    Console.WriteLine(service.GetOccupancyReport());
    Console.WriteLine();
}


Console.WriteLine("  Patient Admissions, Transfers & Discharges");
Console.WriteLine();

// Scenario 1
// Cardiology: 4 of 15 beds occupied
// 1. Admit patient to Cardiology
// 2. Discharge with destination Home


Console.WriteLine("Scenario 1                  ");

var hospital1 = HospitalFactory.CreateWithDefaultWards();
hospital1.GetWard("Cardiology").SetInitialOccupancy(4);
hospital1.GetWard("Renal").SetInitialOccupancy(0);
hospital1.GetWard("A&E").SetInitialOccupancy(0);
hospital1.GetWard("Critical Care").SetInitialOccupancy(0);

var service1 = new AdmissionsService(hospital1);
var patient1 = new Patient("Alice Browne");

Console.WriteLine($"  Initial state: Cardiology 4/{hospital1.GetWard("Cardiology").Capacity} beds occupied");
Console.WriteLine();

PrintResult(service1.AdmitPatient(patient1, "Cardiology"));
PrintReport(service1);

PrintResult(service1.DischargePatient(patient1, DischargeDestination.Home));
PrintReport(service1);

// Scenario 2
// Renal: 6 of 10 beds occupied, Cardiology: 12 of 15 beds occupied
// 1. Admit to Renal
// 2. Transfer to Cardiology
// 3. Discharge with destination Other

Console.WriteLine("Scenario 2                 ");

var hospital2 = HospitalFactory.CreateWithDefaultWards();
hospital2.GetWard("Renal").SetInitialOccupancy(6);
hospital2.GetWard("Cardiology").SetInitialOccupancy(12);
hospital2.GetWard("A&E").SetInitialOccupancy(0);
hospital2.GetWard("Critical Care").SetInitialOccupancy(0);

var service2 = new AdmissionsService(hospital2);
var patient2 = new Patient("James Patel");

Console.WriteLine($"  Initial state: Renal 6/{hospital2.GetWard("Renal").Capacity}, Cardiology 12/{hospital2.GetWard("Cardiology").Capacity}");
Console.WriteLine();

PrintResult(service2.AdmitPatient(patient2, "Renal"));
PrintReport(service2);

PrintResult(service2.TransferPatient(patient2, "Cardiology"));
PrintReport(service2);

PrintResult(service2.DischargePatient(patient2, DischargeDestination.Other));
PrintReport(service2);

// Scenario 3
// A&E: 19 of 20 beds occupied, Critical Care: 2 of 8 beds occupied
// 1. Admit to A&E
// 2. Transfer to Critical Care
// 3. Discharge with destination Died


Console.WriteLine("Scenario 3                  ");

var hospital3 = HospitalFactory.CreateWithDefaultWards();
hospital3.GetWard("A&E").SetInitialOccupancy(19);
hospital3.GetWard("Critical Care").SetInitialOccupancy(2);
hospital3.GetWard("Cardiology").SetInitialOccupancy(0);
hospital3.GetWard("Renal").SetInitialOccupancy(0);

var service3 = new AdmissionsService(hospital3);
var patient3 = new Patient("Margaret Ellis");

Console.WriteLine($"  Initial state: A&E 19/{hospital3.GetWard("A&E").Capacity}, Critical Care 2/{hospital3.GetWard("Critical Care").Capacity}");
Console.WriteLine();

PrintResult(service3.AdmitPatient(patient3, "A&E"));
PrintReport(service3);

PrintResult(service3.TransferPatient(patient3, "Critical Care"));
PrintReport(service3);

PrintResult(service3.DischargePatient(patient3, DischargeDestination.Died));

if (patient3.IsDeceased)
    Console.WriteLine($"  [INFO] {patient3.Name} marked as deceased. Date of death: {patient3.DateOfDeath:dd MMM yyyy HH:mm}");

PrintReport(service3);


// Scenario 4
// Cardiology: 14 of 15 beds occupied
// 1. Patient 1 admitted to Cardiology  -> succeeds (fills the last bed)
// 2. Patient 2 admitted to Cardiology  -> fails (ward full)


Console.WriteLine("Scenario 4                 ");

var hospital4 = HospitalFactory.CreateWithDefaultWards();
hospital4.GetWard("Cardiology").SetInitialOccupancy(14);
hospital4.GetWard("Renal").SetInitialOccupancy(0);
hospital4.GetWard("A&E").SetInitialOccupancy(0);
hospital4.GetWard("Critical Care").SetInitialOccupancy(0);

var service4 = new AdmissionsService(hospital4);
var patient4a = new Patient("Robert Nguyen");
var patient4b = new Patient("Susan Carter");

Console.WriteLine($"  Initial state: Cardiology 14/{hospital4.GetWard("Cardiology").Capacity} beds occupied (1 remaining)");
Console.WriteLine();

PrintResult(service4.AdmitPatient(patient4a, "Cardiology"));
PrintReport(service4);

PrintResult(service4.AdmitPatient(patient4b, "Cardiology"));
PrintReport(service4);

Console.WriteLine("  All scenarios complete.");

