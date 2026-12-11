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



