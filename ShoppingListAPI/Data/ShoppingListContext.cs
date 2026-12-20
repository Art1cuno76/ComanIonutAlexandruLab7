using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Data;

public class ShoppingListContext(
    DbContextOptions<ShoppingListContext> options) : DbContext(options)
{
    public DbSet<ShopList> ShopList { get; set; } = default!;
}