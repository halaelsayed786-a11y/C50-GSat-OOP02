//a- What is the difference between a class and a struct? 
//Class is refrence type and it support inheritance  , struct is value type and not support inheritance
//b) Why are classes more suitable than structs for large applications? 
//beacuse they support inheritance and copying refrence is cheaper than copying large struct

public class Shipment
{

    public string TrackingCode { get; set; }
}
    public class ExpressShipment : Shipment
{
public decimal ExtraFee { get; set; }
}

//a) Which class is the parent class? Shipment
//b) Which class is the child class?ExpressShipment
//c) What members are inherited by ExpressShipment? it inerit TrackingCode
//d) Why is inheritance better than duplicating the same code in multiple classes? duplicate code is not correct as if we have bud we need to fix in many places  and it will make the code long and difficult to understand


#region 3

// DeliveryAddress stays a struct (value object)
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
#endregion

#region 4

// 2. Shipment struct
// ---------------------------------------------------------
public struct StandardShipment
{
    // Private fields
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    // Public property
    public DeliveryAddress Destination { get; set; }

    // Read-only from outside
    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // Public getter, private setter
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Calculated property (not stored)
    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    // Constructor 1: default values
    public StandardShipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50,
               new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Constructor 2: all values
    public StandardShipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        // Safe valid defaults first (all fields assigned before property use)
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;
        Destination = destination;

        // Apply validation through properties (invalid -> keeps default)
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion



