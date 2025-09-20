namespace SQL_Injection_Web.Models
{
    public class Instrument
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Brand { get; set; }
        public bool IsAdminOnly { get; set; }
    }
}
