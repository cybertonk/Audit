using System;

namespace Audit
{
    // Auditor class
    class Auditor
    {
        public string Name { get; set; }
        public string Phone { get; set; }

        public Auditor(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }

    // Business class containing an Auditor object
    class Business
    {
        public string BusinessName { get; set; }
        public string BusinessType { get; set; }
        public string BusinessAddress { get; set; }
        public Auditor AuditorInfo { get; set; }

        public Business(string name, string type, string address, Auditor auditor)
        {
            BusinessName = name;
            BusinessType = type;
            BusinessAddress = address;
            AuditorInfo = auditor;
        }

        // Display method
        public void Display()
        {
            Console.WriteLine("=== Business Audit Information ===\n");
            Console.WriteLine($"Business Name: {BusinessName}");
            Console.WriteLine($"Business Type: {BusinessType}");
            Console.WriteLine($"Business Address: {BusinessAddress}\n");

            Console.WriteLine("Auditor Information:");
            Console.WriteLine($"Auditor Name: {AuditorInfo.Name}");
            Console.WriteLine($"Auditor Phone: {AuditorInfo.Phone}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create Auditor object (updated)
            Auditor auditor = new Auditor("Jonathan Tonk", "555-123-4567");

            // Create Business object and attach auditor
            Business biz = new Business(
                "Gotham City Comics",
                "Retail",
                "123 Wayne Ave, Gotham City",
                auditor
            );

            // Display all information
            biz.Display();

            Console.WriteLine("\n=== End of Program ===");
        }
    }
}
