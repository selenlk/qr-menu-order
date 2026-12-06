namespace KahveDuragi.Models.ViewModels;

/// <summary>Menü sayfasının (Menu/Index) ihtiyaç duyduğu her şey.</summary>
public class MenuViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();

    public int? SelectedCategoryId { get; set; }
    public string? SearchTerm { get; set; }

    public string? ActiveTableLabel { get; set; }
}
