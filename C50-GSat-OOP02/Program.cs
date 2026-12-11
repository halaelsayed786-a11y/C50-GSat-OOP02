//a- What is the difference between a class and a struct? 
//Class is refrence type and it support inheritance  , struct is value type and not support inheritance
//b) Why are classes more suitable than structs for large applications? 
//beacuse they support inheritance and copying refrence is cheaper than copying large struct

/*public class Shipment
{

    public string TrackingCode { get; set; }
}
    public class ExpressShipment : Shipment
{
public decimal ExtraFee { get; set; }
}*/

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

// Shipment (base class)
// ---------------------------------------------------------
public class Shipment
{
    private string _trackingCode = "UNKNOWN";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    public DeliveryAddress Destination { get; set; }

    // Read-only from outside
    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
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

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Calculated, virtual so child classes can override it
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Title printed at the top of PrintShipment
    protected virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    // Constructor 1: default values
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50,
               new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Constructor 2: all values
    public Shipment(string trackingCode, string description, decimal weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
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

    public void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        PrintExtraDetails();
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    // Child classes print their extra properties here
    protected virtual void PrintExtraDetails()
    {
    }
}
#endregion

#region 5
// StandardShipment
// ---------------------------------------------------------
public class StandardShipment : Shipment
{
    protected override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    public StandardShipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
#endregion

#region 6
// ExpressShipment
// ---------------------------------------------------------
public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    protected override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination,
                           decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
    }
}
#endregion

#region 7
// InternationalShipment
// ---------------------------------------------------------
public class InternationalShipment : Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    protected override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}
#endregion
#region 8
// DeliveryCenter (class)
// ---------------------------------------------------------
public class DeliveryCenter
{
    private const int Capacity = 20;
    private readonly Shipment?[] _shipments = new Shipment?[Capacity];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unnamed Center" : centerName;
    }

    // Integer indexer
    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _shipments.Length)
                return null;
            return _shipments[index];
        }
        set
        {
            if (index < 0 || index >= _shipments.Length)
                return;
            _shipments[index] = value;
        }
    }

    // String indexer (tracking code)
    public Shipment? this[string trackingCode]
    {
        get
        {
            foreach (Shipment? s in _shipments)
            {
                if (s != null && s.TrackingCode == trackingCode)
                    return s;
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            Shipment? s = _shipments[i];
            if (s != null && s.TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        foreach (Shipment? s in _shipments)
        {
            if (s == null)
                continue;

            s.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("-------");
            Console.WriteLine();
        }
    }
}
#endregion