namespace CompanyProductApi.Models.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }

        // This is the missing property!
        public int CompanyId { get; set; }
    }
}
//////////////////////Creating product//////////
//////////////////////Client to API/////////