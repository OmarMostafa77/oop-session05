public class InternationalShipment : Shipment, IInsurable
{
    private string destinationCountry = "Unknown";
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
        TrackingStatus = "Delivered";
    }

    public override string ShipmentType
    {
        get { return "International"; }
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report: {TrackingCode} to {DestinationCountry}, Customs Fee {CustomsFee} EGP");
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }

    public override string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}