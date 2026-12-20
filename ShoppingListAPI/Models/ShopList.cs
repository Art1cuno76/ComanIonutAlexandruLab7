using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }

    [Required]
    [StringLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(
        typeof(decimal),
        "0.01",
        "999999999",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Bugetul trebuie sa fie pozitiv.")]
    public decimal Budget { get; set; }
}