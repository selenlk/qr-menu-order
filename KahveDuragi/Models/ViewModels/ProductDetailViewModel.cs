namespace KahveDuragi.Models.ViewModels;

/// <summary>Menu/Detail sayfası: ürün + aynı kategoriden öneriler.</summary>
public class ProductDetailViewModel
{
    public Product Product { get; set; } = new();
    public List<Product> SimilarProducts { get; set; } = new();
}
