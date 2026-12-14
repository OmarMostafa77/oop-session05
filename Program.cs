#region Part 01: Theoretical Questions

/*

Q1 a) The variable only gets a copy of the reference, so both variables point
   to the same object in memory.
Q1 b) No, assigning does not create a new object. It is still one object with
   two names.
Q1 c) Copying an object creates a new object with the same data. Copying a
   reference just creates another variable that points to the same object.

Q2 a) Shallow copy creates a new object, but reference-type members only copy
   their reference (they are shared).
Q2 b) Deep copy creates a new object and also new copies of the objects it
   references.
Q2 c) The original and the copy share the same referenced objects.
Q2 d) The copy gets its own separate copies of them.
Q2 e) When we copy a shipment and change the address of the copy, deep copy is
   safer because the address of the original shipment stays unchanged.

Q3 a) A static field belongs to the class and has one value shared by all
   objects. An instance field belongs to each object and every object has its
   own copy.
Q3 b) A static method belongs to the class and is called with the class name.
   It cannot directly access instance members, because it has no object.
Q3 c) A static constructor initializes static members. It has no access
   modifier and no parameters, and it runs automatically once, before the
   class is used for the first time.
Q3 d) A static class has only static members. We cannot create an object from
   it.

Q4 a) An extension method adds a new method to an existing type without
   changing the type itself.
Q4 b) The this keyword.
Q4 c) In a static class.
Q4 d) No, it can only use the public members of the class.

Q5 a) A partial class is one class split into multiple files using the partial
   keyword. The compiler combines them into one class.
Q5 b) To organize a big class, to let people work on different parts, and to
   keep generated code separate from our code.
Q5 c) A partial method is declared in one part of a partial class and can be
   implemented in another part.
Q5 d) If it has no implementation, the compiler removes the declaration and
   all the calls to it, and the program still works.
*/
#endregion
internal class Program
{
    static void Main(string[] args)
    {
        DeliveryUtilities.PrintSystemTitle();
        Shipment.GetTotalShipmentsCreated();
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Creating Shipments...");
        DeliveryUtilities.PrintSeparator();

        StandardShipment standard = ReadStandardShipment();
        Console.WriteLine("Standard Shipment Created");
        ExpressShipment express = ReadExpressShipment();
        Console.WriteLine("Express Shipment Created");
        InternationalShipment international = ReadInternationalShipment();
        Console.WriteLine("International Shipment Created");
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintSection("Object Copying");
        Shipment shipment1 = standard;
        Shipment shipment2 = shipment1;
        Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
        Console.WriteLine($"Same Object : {shipment1 == shipment2}");
        Shipment copied = shipment1.CopyShipment();
        Console.WriteLine($"Copied Shipment : {copied.TrackingCode}");
        Console.WriteLine($"Same Object (CopyShipment) : {shipment1 == copied}");

        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Shallow Copy");
        DeliveryUtilities.PrintSubSeparator();
        Shipment shallow = shipment1.ShallowCopy();
        Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        shallow.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object : {shipment1.Destination == shallow.Destination}");

        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Deep Copy");
        DeliveryUtilities.PrintSubSeparator();
        Shipment original = express;
        Shipment deep = original.DeepCopy();
        Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        deep.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object : {original.Destination == deep.Destination}");

        DeliveryUtilities.PrintSection("Extension Methods");
        Console.WriteLine(standard.GetSummary());
        Console.WriteLine(express.GetSummary());
        Console.WriteLine(international.GetSummary());
        Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
        Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");

        DeliveryUtilities.PrintSection("Tracking Status");
        standard.UpdateTrackingStatus("Out For Delivery");

        DeliveryUtilities.PrintSection("Static Utilities");
        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine("Delivery Center");
        DeliveryUtilities.PrintSubSeparator();
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintSection("Partial Method");
        express.UpdateTrackingStatus("Delivered");

        DeliveryUtilities.PrintSection("Assignment 04 Features");
        DeliveryCenter center = new DeliveryCenter(ReadString("Enter center name: "));
        AddShipmentToCenter(center, standard);
        AddShipmentToCenter(center, express);
        AddShipmentToCenter(center, international);
        Console.WriteLine();
        center.PrintAllShipments();
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Tracking Status");
        DeliveryUtilities.PrintSeparator();
        center.PrintTrackingStatuses();
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Insurance");
        DeliveryUtilities.PrintSeparator();
        Console.Write("Standard Shipment ");
        DeliveryReport.PrintInsurance(standard);
        Console.Write("Express Shipment ");
        DeliveryReport.PrintInsurance(express);
        Console.Write("International Shipment ");
        DeliveryReport.PrintInsurance(international);

        DeliveryUtilities.PrintSection("Assignment Completed");
    }

    public static void AddShipmentToCenter(DeliveryCenter center, Shipment shipment)
    {
        if (center.AddShipment(shipment))
            Console.WriteLine("Shipment Added Successfully.");
        else
            Console.WriteLine("Not Added");
    }

    public static int ReadInteger(string message)
    {
        bool isParsed;
        int value;
        do
        {
            Console.Write(message);
            isParsed = int.TryParse(Console.ReadLine(), out value);
        } while (!isParsed);
        return value;
    }

    public static decimal ReadDecimal(string message)
    {
        bool isParsed;
        decimal value;
        do
        {
            Console.Write(message);
            isParsed = decimal.TryParse(Console.ReadLine(), out value);
        } while (!isParsed);
        return value;
    }

    public static string ReadString(string message)
    {
        string value;
        do
        {
            Console.Write(message);
            value = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(value));
        return value;
    }

    public static DeliveryAddress ReadAddress()
    {
        string city = ReadString("Enter city: ");
        string street = ReadString("Enter street: ");
        int buildingNumber = ReadInteger("Enter building number: ");
        return new DeliveryAddress(city, street, buildingNumber);
    }

    public static StandardShipment ReadStandardShipment()
    {
        Console.WriteLine("Enter Standard Shipment Details: ");
        string trackingCode = ReadString("Enter tracking code: ");
        string description = ReadString("Enter description: ");
        decimal weight = ReadDecimal("Enter weight: ");
        decimal deliveryFee = ReadDecimal("Enter delivery fee: ");
        DeliveryAddress address = ReadAddress();
        return new StandardShipment(trackingCode, description, weight, deliveryFee, address);
    }

    public static ExpressShipment ReadExpressShipment()
    {
        Console.WriteLine("Enter Express Shipment Details: ");
        string trackingCode = ReadString("Enter tracking code: ");
        string description = ReadString("Enter description: ");
        decimal weight = ReadDecimal("Enter weight: ");
        decimal deliveryFee = ReadDecimal("Enter delivery fee: ");
        DeliveryAddress address = ReadAddress();
        decimal extraFee = ReadDecimal("Enter extra fee: ");
        return new ExpressShipment(trackingCode, description, weight, deliveryFee, address, extraFee);
    }

    public static InternationalShipment ReadInternationalShipment()
    {
        Console.WriteLine("Enter International Shipment Details: ");
        string trackingCode = ReadString("Enter tracking code: ");
        string description = ReadString("Enter description: ");
        decimal weight = ReadDecimal("Enter weight: ");
        decimal deliveryFee = ReadDecimal("Enter delivery fee: ");
        DeliveryAddress address = ReadAddress();
        string country = ReadString("Enter destination country: ");
        decimal customsFee = ReadDecimal("Enter customs fee: ");
        return new InternationalShipment(trackingCode, description, weight, deliveryFee, address, country, customsFee);
    }
}