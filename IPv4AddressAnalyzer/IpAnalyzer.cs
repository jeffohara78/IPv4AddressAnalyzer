using System;

namespace IPv4AddressAnalyzer
{
    // Handles all IPv4 address analysis logic.
    public class IpAnalyzer
    {
        // Starts the IP address analysis process.
        public void AnalyzeIpAddress()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("        ANALYZE IP ADDRESS");
            Console.WriteLine("================================");

            Console.WriteLine("This tool checks an IPv4 address and explains what kind of address it is.");
            Console.WriteLine("An IPv4 address is like a network address for a device, website, router, or server.");
            Console.WriteLine("The goal is to help you understand whether the address looks private, public, local, or possibly misconfigured.");
            Console.WriteLine();
            Console.WriteLine("Example format: 192.168.1.10");
            Console.WriteLine();

            Console.WriteLine("Common places you may find an IP address:");
            Console.WriteLine("- Router or Wi-Fi settings");
            Console.WriteLine("- Windows Command Prompt using: ipconfig");
            Console.WriteLine("- Mac/Linux Terminal using: ifconfig or ip addr");
            Console.WriteLine("- Network printer settings");
            Console.WriteLine("- Security logs or firewall alerts");
            Console.WriteLine("- Router admin page connected devices list");
            Console.WriteLine();

            Console.WriteLine("Examples you can test:");
            Console.WriteLine("- 192.168.1.10  usually a home/private network address");
            Console.WriteLine("- 10.0.0.25     commonly used inside organizations");
            Console.WriteLine("- 127.0.0.1     loopback address, meaning this computer");
            Console.WriteLine("- 169.254.1.5   often appears when DHCP fails");
            Console.WriteLine("- 8.8.8.8       public Google DNS address");
            Console.WriteLine();

            Console.WriteLine("Only enter the numbers and dots.");
            Console.WriteLine("Do not include http://, www, spaces, or extra words.");
            Console.WriteLine();

            Console.Write("Enter an IPv4 address to analyze: ");

            string input = Console.ReadLine().Trim();

            IpAnalysisResult result = Analyze(input);

            DisplayResult(result);
        }

        // Analyzes the IP address and returns an IpAnalysisResult object.
        private IpAnalysisResult Analyze(string ipAddress)
        {
            // Splits the IP address into parts using the dot as the separator.
            string[] parts = ipAddress.Split('.');

            // IPv4 addresses must have exactly 4 parts.
            if (parts.Length != 4)
            {
                // Returns an invalid result if the address does not have 4 parts.
                return new IpAnalysisResult(
                    ipAddress,
                    false,
                    "Invalid",
                    "An IPv4 address must contain exactly four numbers separated by periods."
                );
            }

            // Creates an integer array to store the 4 numeric sections.
            int[] numbers = new int[4];

            // Loops through all 4 parts of the IP address.
            for (int i = 0; i < parts.Length; i++)
            {
                // Attempts to convert the current part into an integer.
                bool isNumber = int.TryParse(parts[i], out int number);

                // Checks whether conversion failed.
                if (!isNumber)
                {
                    // Returns invalid if one section is not a number.
                    return new IpAnalysisResult(
                        ipAddress,
                        false,
                        "Invalid",
                        "Each section of an IPv4 address must be a number."
                    );
                }

                // Checks whether the number is outside the valid IPv4 range.
                if (number < 0 || number > 255)
                {
                    // Returns invalid if any number is less than 0 or greater than 255.
                    return new IpAnalysisResult(
                        ipAddress,
                        false,
                        "Invalid",
                        "Each IPv4 number must be between 0 and 255."
                    );
                }

                // Stores the valid number in the numbers array.
                numbers[i] = number;
            }

            // Checks for loopback addresses, such as 127.0.0.1.
            if (numbers[0] == 127)
            {
                // Returns a loopback result.
                return new IpAnalysisResult(
                    ipAddress,
                    true,
                    "Loopback",
                    "This address is used by a computer to refer to itself."
                );
            }

            // Checks for APIPA addresses, such as 169.254.x.x.
            if (numbers[0] == 169 && numbers[1] == 254)
            {
                // Returns an APIPA result.
                return new IpAnalysisResult(
                    ipAddress,
                    true,
                    "APIPA",
                    "This address is usually assigned automatically when DHCP fails."
                );
            }

            // Checks for 10.0.0.0 through 10.255.255.255 private range.
            if (numbers[0] == 10)
            {
                // Returns a private IP result.
                return new IpAnalysisResult(
                    ipAddress,
                    true,
                    "Private",
                    "This address belongs to the private 10.0.0.0/8 network range."
                );
            }

            // Checks for 172.16.0.0 through 172.31.255.255 private range.
            if (numbers[0] == 172 && numbers[1] >= 16 && numbers[1] <= 31)
            {
                // Returns a private IP result.
                return new IpAnalysisResult(
                    ipAddress,
                    true,
                    "Private",
                    "This address belongs to the private 172.16.0.0/12 network range."
                );
            }

            // Checks for 192.168.0.0 through 192.168.255.255 private range.
            if (numbers[0] == 192 && numbers[1] == 168)
            {
                // Returns a private IP result.
                return new IpAnalysisResult(
                    ipAddress,
                    true,
                    "Private",
                    "This address belongs to the private 192.168.0.0/16 network range."
                );
            }

            // If none of the special/private ranges matched, classify it as public.
            return new IpAnalysisResult(
                ipAddress,
                true,
                "Public",
                "This address appears to be publicly routable unless reserved by another special-use range."
            );
        }

        // Displays the analysis result to the user in plain language.
        private void DisplayResult(IpAnalysisResult result)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("        IP ADDRESS RESULT");
            Console.WriteLine("================================");

            Console.WriteLine($"You entered: {result.IpAddress}");
            Console.WriteLine();

            if (!result.IsValid)
            {
                Console.WriteLine("Result: This is NOT a valid IPv4 address.");
                Console.WriteLine();
                Console.WriteLine("What this means:");
                Console.WriteLine(result.Explanation);
                Console.WriteLine();
                Console.WriteLine("A valid IPv4 address should look like this:");
                Console.WriteLine("192.168.1.10");
                Console.WriteLine();
                Console.WriteLine("It must have four number sections separated by periods.");
                Console.WriteLine("Each number must be between 0 and 255.");
                return;
            }

            Console.WriteLine("Result: This is a valid IPv4 address.");
            Console.WriteLine($"Category: {result.Category}");
            Console.WriteLine();

            Console.WriteLine("Plain-English explanation:");

            if (result.Category == "Private")
            {
                Console.WriteLine("This IP address is most likely used inside a home, school, or business network.");
                Console.WriteLine("It usually cannot be reached directly from the public internet.");
                Console.WriteLine("Examples include devices like laptops, phones, printers, routers, or work computers.");
            }
            else if (result.Category == "Public")
            {
                Console.WriteLine("This IP address appears to be used on the public internet.");
                Console.WriteLine("Public IP addresses are often used by websites, internet services, routers, or external servers.");
                Console.WriteLine("If you found this in a log, it may represent an outside device or internet-facing system.");
            }
            else if (result.Category == "Loopback")
            {
                Console.WriteLine("This IP address points back to the same computer you are using.");
                Console.WriteLine("It is commonly used for testing software, servers, or network tools locally.");
                Console.WriteLine("The most common loopback address is 127.0.0.1.");
            }
            else if (result.Category == "APIPA")
            {
                Console.WriteLine("This IP address often appears when a device failed to get a normal network address.");
                Console.WriteLine("This can happen when DHCP is not working or the device cannot contact the router.");
                Console.WriteLine("In plain terms, the device may be connected physically but not properly joined to the network.");
            }

            Console.WriteLine();
            Console.WriteLine("Technical note:");
            Console.WriteLine(result.Explanation);
        }
    }
}