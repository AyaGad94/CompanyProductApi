namespace CompanyProductApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public int CompanyId { get; set; }
        public  virtual Company Company { get; set; } // lazy loading = fetch fixed cloumns..types of lazy laoding
    }
}
