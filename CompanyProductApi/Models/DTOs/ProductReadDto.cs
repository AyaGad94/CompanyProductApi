namespace CompanyProductApi.Models.DTOs
{
    public class ProductReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public CompanyReadDto Company { get; set; } = null!;
    }
}
////////////// used for reading data from the API///////////////////
/////////////////Returning product from API TO CLIENT/////////////////