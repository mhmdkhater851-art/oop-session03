namespace oop_session03
{
    internal class Program
    {
        static bool isParsed;
        static void ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination)
        {

            Console.Write("TrackingCode: ");
            trackingCode = Console.ReadLine();
            Console.Write("Description: ");
            description = Console.ReadLine();
            do
            {
                Console.Write("Weight:");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
            } while (!isParsed);
            do
            {
                Console.Write("DeliveryFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
            } while (!isParsed);
            Console.Write("City:");
            string? city = Console.ReadLine();

            Console.Write("Street: ");
            string? street = Console.ReadLine();

            int buildingNumber;
            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNumber);
            } while (!isParsed);

            destination = new DeliveryAddress(city!, street!, buildingNumber);

        }
        static StandardShipment CreateStandardShipment()
        {
            Console.WriteLine("=== Enter Standard Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }
        static ExpressShipment CreateExpressShipment()
        {
            Console.WriteLine("\n=== Enter Express Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            decimal extraFee;

            do
            {
                Console.Write("Enter ExtraFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out extraFee);
            } while (!isParsed);
            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }
        static InternationalShipment CreateInternationalShipment()
        {
            Console.WriteLine("\n=== Enter International Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            string destinationCountry;
            decimal customsFee;
            Console.Write("Enter the DestinationCountry: ");
            destinationCountry = Console.ReadLine()!;
            do
            {
                Console.Write("Enter CustomsFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out customsFee);
            } while (!isParsed);
            return new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee);
        }
      static void Main(string[] args)
      {

            #region Q01
            //Overloading, Overriding, and Binding
            // a) What is the difference between Method Overloading and Method Overriding?
            // Method Overloading ==> Allows a class to have multiple methods with the same name but different parameters
            //  Method Overloading type of static polymorphism - Resolved at compilation time by compiler
            // Method Overriding ==> Allows a derived class to provide a specific implementation of a method that is already defined in its base class
            // Method Overriding type of Daynamic polymorphism - Resolved at runtime time 

            //b) What is the difference between Static Binding and Dynamic Binding?
            // Static Binding ==> Resolved at compilation time by compiler - Faster - The decision depends on Reference type - occurs with :Method overloading,hiding
            // Dynamic Binding ==> Resolved at runtime - slightly slower - The decision depends on the actual object - occurs with : Method Overriding
            #endregion

            #region Q02
            //Sealed Classes and Methods
            // a) What is the purpose of the sealed keyword when applied to a class?
            // It makes the class non-inheritable . It stops the inheritance chain completely.
            // b) What is the difference between a sealed class and a sealed method?
            // Sealed class: prevents any other class from inheriting from it at all.
            // Sealed method: prevents a derived class from overriding a method again
            // after the method itself has already overridden it from its base class.
            // A sealed class stops inheritance completely while a sealed method only
            // stops further overriding of one specific method and the class itself can still be inherited.
            // c) Can a sealed method be overridden? Why?
            // No a sealed method cannot be overridden.
            // Because the "sealed" keyword tells the compiler to stop the
            // override chain at this point so no further derived class is allowed
            // to provide another implementation for this method. 
            #endregion

            #region Create a Driver
            Driver driver = new Driver(123, "Mohamed Salah", "01555052633");
            #endregion

            #region Create a DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name: ");
            deliveryCenter.CenterName = Console.ReadLine()!;
           
            #endregion

            #region Assign the Driver to the DeliveryCenter.
            deliveryCenter.Driver = driver;
            #endregion

            #region The creation of the three types of shipments
            StandardShipment standardShipment = CreateStandardShipment();
            ExpressShipment expressShipment = CreateExpressShipment();
            InternationalShipment internationalShipment = CreateInternationalShipment();
            
            #endregion

            #region Add all shipments to the DeliveryCenter
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
            #endregion
           
            #region Print all shipments using PrintAllShipments() & Call DeliveryHelper.PrintShipmentDetails() 
            deliveryCenter.PrintAllShipments();
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            
            #endregion

            #region Demonstrate both versions of UpdateWeight()
            standardShipment.UpdateWeight(15);
            Console.WriteLine($"Updated Weight (1 parameter): {standardShipment.Weight}");

            standardShipment.UpdateWeight(15, 2.5m);
            Console.WriteLine($"Updated Weight (2 parameters): {standardShipment.Weight}");
            
            #endregion

            #region Build a Shipment[] holding mixed types and print all of them in a loop
            Shipment[] shipments =
                {
                standardShipment , expressShipment , internationalShipment
                };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }

            #endregion

            #region Demonstrate the sealed class and sealed method
            // 1. Sealed Class ==> (CompletedShipment):
            // Can be instantiated normally CompletedShipment completedShipment = new CompletedShipment(...); 
            // but no class can inherit from it

            // 2. Sealed Method ==> (GenerateCustomsReport in PriorityInternationalShipment):
            // Can be called normally on an object, and PriorityInternationalShipment can still be inherited
            // but any derived class cannot override GenerateCustomsReport() again 
            #endregion

            Console.Clear();
            Console.WriteLine("\x1b[3J"); //==> I wrote it because I want to  get the same Expected Output

            #region Expected Output
            Console.WriteLine("====================================");
            Console.WriteLine($"Delivery Center: {deliveryCenter.CenterName}");
            Console.WriteLine("====================================");
            Console.WriteLine($"\n \n Driver: {driver.FullName} \n");
            Console.WriteLine("------------------------------------\n");
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");
            Console.WriteLine($"Updated Weight : {standardShipment.UpdateWeight(22)} KG");
            Console.WriteLine($"Updated Weight After Packing {standardShipment.UpdateWeight(22,3)} KG");
            Console.WriteLine("\n------------------------------------\n");

            #endregion




        }

    }
}