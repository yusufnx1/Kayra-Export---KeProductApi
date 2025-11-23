namespace KeProduct.Application.Dtos
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
