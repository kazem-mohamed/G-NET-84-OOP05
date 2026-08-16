using SmartDeliveryManagementSystem.Contracts;

namespace SmartDeliveryManagementSystem.Models;

public sealed class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost => DeliveryFee;

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
    }
}
