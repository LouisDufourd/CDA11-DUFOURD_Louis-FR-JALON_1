namespace Mon_E_commerce.Models
{
    public class User
    {
        public int User_id { get; set; }
        public string Name { get; set; }
        public string Firstname { get; set; }
        public string Email { get; set; }
        public DateTime Created_at { get; set; }
        public bool Admin { get; set; }
        public Address Address { get; set; }
        public Cart? Cart { get; set; }
    }
}
