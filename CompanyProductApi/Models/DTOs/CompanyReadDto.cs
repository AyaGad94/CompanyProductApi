namespace CompanyProductApi.Models.DTOs
{
    public class CompanyReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ProductReadDto> Products { get; set; }
    }
}
