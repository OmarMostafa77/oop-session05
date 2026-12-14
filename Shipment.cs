public abstract partial class Shipment
{
    private static int TotalShipmentsCreated;

    private string trackingCode = "UNKNOWN";
    private string description = "Unknown";
    private decimal weight = 1;
    private decimal deliveryFee = 50;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public abstract string ShipmentType { get; }

    public abstract decimal EstimatedCost { get; }

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public Shipment(string trackingCode)
    {
        TotalShipmentsCreated++;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        TrackingCode = trackingCode;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (packingWeight >= 0)
            Weight = newWeight + packingWeight;
    }

    public abstract void PrintShipment();

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    public Shipment CopyShipment()
    {
        return ShallowCopy();
    }

    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
        return copy;
    }

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}