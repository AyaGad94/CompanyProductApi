namespace CompanyProductApi.Models.DTOs
{
    public class CompanyCreateDto
    {
        public string Name { get; set; }
        public List<ProductCreateDto> Products { get; set; }
    }
}
