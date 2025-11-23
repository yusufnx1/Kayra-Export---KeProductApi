namespace KeProduct.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }          // Primary Key
        public string Name { get; set; } = null!;  // Ürün adı
        public decimal Price { get; set; }   // Fiyat
        public int Stock { get; set; }       // Stok adedi
    }
}
