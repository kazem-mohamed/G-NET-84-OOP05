namespace SmartDeliveryManagementSystem.Models;

#region Question 9 - Partial Shipment Class
public abstract partial class Shipment
{
    public string TrackingStatus { get; private set; }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is {TrackingStatus}.";
}
#endregion
