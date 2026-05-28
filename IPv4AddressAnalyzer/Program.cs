/* Jeff O'Hara
 * 5-28-26
 * 
 * IPv4 Address Analyzer tool. This app helps novice users as well as experienced users
 * simply analying an IP address and providing feedback on that IP address.
 * By analyzing, it answers if the IP address is valid, what type it is, 
 * where it's commonly used and if it's local or an internet address
 */

using System;

namespace IPv4AddressAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        { 
            // Creates 1 IpAnalyzer object to handle the analsis work
            IpAnalyzer analyzer = new IpAnalyzer();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===============================================");
                Console.WriteLine("              IPv4 Address Analyzer      ");
                Console.WriteLine("===============================================");
                Console.WriteLine("Validate and classify IPv4 addresses");
                Console.WriteLine();
                Console.WriteLine("1. Analyze an IPv4 Address");
                Console.WriteLine("2. Exit");
                
                
                Console.Write("\nEnter your choice, 1 or 2.");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    analyzer.AnalyzeIpAddress();
                }
                else if (choice == "2")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid option, please choose 1 or 2.");
                }
            }
        }
    }
}





