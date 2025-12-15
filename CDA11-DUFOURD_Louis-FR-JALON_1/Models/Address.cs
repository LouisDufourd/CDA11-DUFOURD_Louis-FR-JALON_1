namespace Mon_E_commerce.Models
{
    public class Address
    {
        public int Address_id { get; set; }
        public string Street_number { get; set; }
        public string Street_name { get; set; }
        public string City { get; set; }
        public string Postcode { get; set; }
        public string Country { get; set; }
        public DateTime Created_at { get; set; }
    }
}
