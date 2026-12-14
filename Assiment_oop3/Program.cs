using AssimentOOP2;

namespace Assiment_oop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What is the difference between Method Overloading and Method Overriding?
            // Method Overloading same name but change at the signature ,static
            // Method overridding it has key as virtual and override , used in inheritance ,dinamic

            //b) What is the difference between Static Binding and Dynamic Binding?
            // static in compiler time , varible,overloading
            // dynamic in run time , object,overriding
            #endregion
            #region Question2
            //a) What is the purpose of the sealed keyword when applied to a class?
            // it stop inheritance from this

            //b) What is the difference between a sealed class and a sealed method?
            //it stop inheritance from this
            //it stop changing it and overriding

            //c) Can a sealed method be overridden? Why?
            // No, because the sealed keyword prevents any derived class from overriding it further.

            #endregion
            #region Question3
            //part02
            Driver driver = new Driver(555,"mustafa",010);
            DeliveryCenter deliveryCenter = new DeliveryCenter("eldoky");
            deliveryCenter.Driver = driver;

            DeliveryAddress deliveryAddress1 = new DeliveryAddress("cairo", "5 street",15);
            StandardShipment standardShipment = new StandardShipment("SH501","Computer",20,80, deliveryAddress1);


            DeliveryAddress deliveryAddress2 = new DeliveryAddress("Alx", "6 street", 16);
            ExpressShipment expressShipment = new ExpressShipment("sh502", "Laptop", 25, 50, deliveryAddress2,30);



            DeliveryAddress deliveryAddress3 = new DeliveryAddress("Aswan", "7 street", 17);
            InternationalShipment internationalShipment = new InternationalShipment("Sh503", "Mouse", 1, 50, deliveryAddress3, 40, "Egypt");



            deliveryCenter.AddShipment(standardShipment);

            deliveryCenter.AddShipment(expressShipment);

            deliveryCenter.AddShipment(internationalShipment);

            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Driver : {deliveryCenter.Driver.FullName}");
            Console.WriteLine("------------------------------------------");
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("==================================");


            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("==================================");

            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("==================================");

            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {internationalShipment.Weight} KG");
            internationalShipment.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {internationalShipment.Weight} KG");
            internationalShipment.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {internationalShipment.Weight} KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] mixed = {  standardShipment, expressShipment, internationalShipment };
            foreach (Shipment s in mixed)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            // CompletedShipment is a sealed class: no class can inherit from it
            // GenerateCustomsReport is a sealed method in PriorityInternationalShipment
            // no class can override it again
            #endregion
        }
    }
}
