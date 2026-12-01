using System;

namespace OOP_Session01_Assignment
{

    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Theoretical part exist in Theoretical-Part.txt file


            #region part2 - practica main method and final result out put

            // A. Create DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            Console.WriteLine("==================================");
            Console.WriteLine(" SMART DELIVERY MANAGEMENT SYSTEM");
            Console.WriteLine("==================================");

            // B and C. Read and add three shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Information:");

                Shipment shipment = ReadShipmentFromUser();

                bool added = deliveryCenter.AddShipment(shipment);

                if (added)
                {
                    Console.WriteLine("Shipment added successfully!");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full!");
                }
            }

            // D. Print three shipments using integer indexer
            Console.WriteLine("\n========== ALL SHIPMENTS ==========");

            for (int i = 0; i < 3; i++)
            {
                deliveryCenter[i].PrintShipment();
            }

            // E. Ask user for tracking code
            Console.Write("\nEnter Tracking Code to search: ");
            string trackingCode = Console.ReadLine() ?? "";

            // F. Search using string indexer
            Shipment foundShipment = deliveryCenter[trackingCode];

            // G. Print result
            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found!");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // H. Demonstrate DeliveryAddress struct copying
            Console.WriteLine("\n========== STRUCT COPY DEMO ==========");

            DeliveryAddress address1 = new DeliveryAddress(
                "Cairo", "Nasr City", 15
            );

            DeliveryAddress address2 = address1;

            // Modify the copied value
            address2.City = "Alexandria";
            address2.Street = "Corniche";
            address2.BuildingNumber = 20;

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("\nCopied Address:");
            Console.WriteLine(address2.GetFullAddress());

            #endregion
        }

        // Read shipment information
        static Shipment ReadShipmentFromUser()
        {
            // Tracking Code
            string trackingCode;

            do
            {
                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.WriteLine("Tracking code cannot be empty!");
                }

            } while (string.IsNullOrWhiteSpace(trackingCode));

            // Description
            string description;

            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(description))
                {
                    Console.WriteLine("Description cannot be empty!");
                }

            } while (string.IsNullOrWhiteSpace(description));

            // Weight
            double weight;

            while (true)
            {
                Console.Write("Weight: ");

                if (double.TryParse(Console.ReadLine(), out weight)
                    && weight > 0)
                {
                    break;
                }

                Console.WriteLine("Please enter a valid positive weight!");
            }

            // Delivery Fee
            decimal deliveryFee;

            while (true)
            {
                Console.Write("Delivery Fee: ");

                if (decimal.TryParse(Console.ReadLine(), out deliveryFee)
                    && deliveryFee > 0)
                {
                    break;
                }

                Console.WriteLine("Please enter a valid positive fee!");
            }

            // Destination
            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            int buildingNumber;

            while (true)
            {
                Console.Write("Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    break;
                }

                Console.WriteLine("Please enter a valid building number!");
            }

            DeliveryAddress destination = new DeliveryAddress(
                city,
                street,
                buildingNumber
            );

            // Create and return Shipment
            return new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination
            );
        }
    }
}
