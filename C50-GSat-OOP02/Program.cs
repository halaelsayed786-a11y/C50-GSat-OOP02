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
#region 9
// Main
// ---------------------------------------------------------
internal class Program
{
    static string ReadText(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? string.Empty;
    }

    static decimal ReadDecimal(string label)
    {
        decimal value;
        Console.Write(label);
        while (!decimal.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number, try again: ");
        return value;
    }

    static int ReadInt(string label)
    {
        int value;
        Console.Write(label);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number, try again: ");
        return value;
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        int building = ReadInt("Building Number: ");
        return new DeliveryAddress(city, street, building);
    }

    static void PrintHeader(string title)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(title);
        Console.WriteLine("========================================");
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        // 1, 2. Create the delivery center and read its name
        Console.WriteLine("Enter Delivery Center Name:");
        DeliveryCenter center = new DeliveryCenter(Console.ReadLine() ?? "");

        // 3, 6. Standard shipment
        Console.WriteLine("\n--- Standard Shipment Data ---");
        string code1 = ReadText("Tracking Code: ");
        string desc1 = ReadText("Description: ");
        decimal weight1 = ReadDecimal("Weight: ");
        decimal fee1 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address1 = ReadAddress();
        StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

        // 4, 6. Express shipment
        Console.WriteLine("\n--- Express Shipment Data ---");
        string code2 = ReadText("Tracking Code: ");
        string desc2 = ReadText("Description: ");
        decimal weight2 = ReadDecimal("Weight: ");
        decimal fee2 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address2 = ReadAddress();
        decimal extraFee = ReadDecimal("Extra Fee: ");
        ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

        // 5, 6. International shipment
        Console.WriteLine("\n--- International Shipment Data ---");
        string code3 = ReadText("Tracking Code: ");
        string desc3 = ReadText("Description: ");
        decimal weight3 = ReadDecimal("Weight: ");
        decimal fee3 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address3 = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadDecimal("Customs Fee: ");
        InternationalShipment international = new InternationalShipment(
            code3, desc3, weight3, fee3, address3, country, customsFee);

        // 7. Add shipments to the center (polymorphism: all are Shipment)
        Console.WriteLine();
        Shipment[] all = { standard, express, international };
        foreach (Shipment s in all)
        {
            if (center.AddShipment(s))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery Center is full.");
        }

        // 8. Print all shipments
        Console.WriteLine();
        PrintHeader($"Delivery Center : {center.CenterName}");
        center.PrintAllShipments();

        // 9. Search using the tracking code indexer
        string searchCode = ReadText("Enter Tracking Code to Search: ");
        Shipment? found = center[searchCode];
        if (found != null)
        {
            Console.WriteLine();
            Console.WriteLine("Shipment found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // 10. Remove a shipment
        Console.WriteLine();
        string removeCode = ReadText("Enter Tracking Code to Remove: ");
        Console.WriteLine();
        if (center.RemoveShipment(removeCode))
            Console.WriteLine("Shipment Removed Successfully.");
        else
            Console.WriteLine("Shipment not found.");

        // 11. Print remaining shipments
        Console.WriteLine();
        PrintHeader("Remaining Shipments");
        center.PrintAllShipments();

        Console.ReadKey();
    }
}

#endregion