namespace IPv4AddressAnalyzer
{
    // Stores the result of analyzing one IPv4 address
    public class IpAnalysisResult
    { 
        public string IpAddress { get; set; }

        public bool IsValid {  get; set; }

        public string Category { get; set; }

        public string Explanation { get; set; }

        // Constructor used to create a completed analysis result
        public IpAnalysisResult(string ipAddress, bool isValid, string category, string explanation)
        { 
            IpAddress = ipAddress;
            IsValid = isValid;
            Category = category;
            Explanation = explanation;
        }
    }
}