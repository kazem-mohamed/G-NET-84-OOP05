using SmartDeliveryManagementSystem.Contracts;
using SmartDeliveryManagementSystem.Models;
using SmartDeliveryManagementSystem.Services;

namespace SmartDeliveryManagementSystem;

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
