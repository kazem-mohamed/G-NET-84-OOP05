using SmartDeliveryManagementSystem.Contracts;
using SmartDeliveryManagementSystem.Models;
using SmartDeliveryManagementSystem.Services;

namespace SmartDeliveryManagementSystem;

#region Part 01 - Theoretical Questions

#region Theory Question 1 - Object Copying
// a) What happens when you assign one object variable to another object variable?
// For a reference type such as Shipment, the assignment copies the reference (the
// memory address the variable points to), not the object itself. Both variables then
// point to the exact same object on the heap.
//
// b) Does assigning one object to another create a new object? Explain.
// No. "Shipment shipment2 = shipment1;" only creates a second variable that refers to
// the same underlying object. No new Shipment instance is allocated, so any change made
// through shipment2 is visible through shipment1 as well, because they are the same
// object in memory.
//
// c) What is the difference between copying an object and copying its reference?
// Copying a reference duplicates the pointer to an existing object, so both variables
// share one instance. Copying an object (via CopyShipment(), ShallowCopy(), or
// DeepCopy()) allocates a distinct object on the heap, so the original and the copy are
// independent instances that can be modified separately, even though they may start
// with identical field values.
#endregion

#endregion

internal static class Program
{
    private const string Separator = "==========================================";

    private static void Main()
    {
        var standardShipment = new StandardShipment(
            trackingCode: "SH001",
            description: "Laptop",
            weight: 2.5m,
            deliveryFee: 95m,
            destination: new DeliveryAddress("10 Tahrir Street", "Cairo", "Egypt"));

        var expressShipment = new ExpressShipment(
            trackingCode: "SH002",
            description: "Medical Supplies",
            weight: 1.2m,
            deliveryFee: 70m,
            destination: new DeliveryAddress("25 Nile Street", "Giza", "Egypt"),
            extraFee: 30m);

        var internationalShipment = new InternationalShipment(
            trackingCode: "SH003",
            description: "Documents",
            weight: 0.8m,
            deliveryFee: 200m,
            destination: new DeliveryAddress("12 Alexanderplatz", "Berlin", "Germany"));

        var deliveryCenter = new DeliveryCenter();
        deliveryCenter.AddShipment(standardShipment);
        deliveryCenter.AddShipment(expressShipment);
        deliveryCenter.AddShipment(internationalShipment);

        ITrackable[] trackableShipments = [standardShipment, expressShipment, internationalShipment];
        IInsurable[] insurableShipments = [standardShipment, expressShipment, internationalShipment];
        var deliveryReport = new DeliveryReport();

        PrintSectionHeader("Delivery Center");
        deliveryCenter.PrintShipmentDetails();

        Console.WriteLine();
        PrintSectionHeader("Tracking Status");
        foreach (var shipment in trackableShipments)
        {
            deliveryReport.PrintShipment(shipment);
        }

        Console.WriteLine();
        PrintSectionHeader("Insurance");
        foreach (var shipment in insurableShipments)
        {
            deliveryReport.PrintInsurance(shipment);
        }

        Console.WriteLine();

        #region Question 1 - Object Copying
        PrintSectionHeader("Object Copying");

        var assignedShipment = standardShipment;
        Console.WriteLine($"Original Shipment  : {standardShipment.TrackingCode}");
        Console.WriteLine($"Assigned Shipment  : {assignedShipment.TrackingCode}");
        Console.WriteLine();
        Console.WriteLine($"Same Object : {ReferenceEquals(standardShipment, assignedShipment)}");
        Console.WriteLine();

        var copiedShipment = standardShipment.CopyShipment();
        Console.WriteLine($"Copied Shipment (CopyShipment) : {copiedShipment.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(standardShipment, copiedShipment)}");
        Console.WriteLine();
        #endregion

        Console.WriteLine(Separator);
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }

    private static void PrintSectionHeader(string title)
    {
        Console.WriteLine(Separator);
        Console.WriteLine(title);
        Console.WriteLine(Separator);
        Console.WriteLine();
    }
}
