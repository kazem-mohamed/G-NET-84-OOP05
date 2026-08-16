namespace SmartDeliveryManagementSystem.Models;

public sealed class DeliveryAddress
{
    public DeliveryAddress(string street, string city, string country)
    {
        Street = RequireValue(street, nameof(street));
        City = RequireValue(city, nameof(city));
        Country = RequireValue(country, nameof(country));
    }

    public string Street { get; }

    public string City { get; }

    public string Country { get; }

    public override string ToString() => $"{Street}, {City}, {Country}";

    private static string RequireValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A delivery address value is required.", parameterName);
        }

        return value.Trim();
    }
}
