using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

   
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList
            .AsNoTracking()
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList is null)
        {
            return NotFound();
        }

        return shopList;
    }

   
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(
        string? text)
    {
        var query = _context.ShopList.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(text))
        {
            text = text.Trim();

            query = query.Where(s => s.Description.Contains(text));
        }

        return await query
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutShopList(
        int id,
        ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        shopList.Description = shopList.Description.Trim();

        if (string.IsNullOrWhiteSpace(shopList.Description))
        {
            return BadRequest("Descrierea este obligatorie.");
        }

        var existing = await _context.ShopList.FindAsync(id);

        if (existing is null)
        {
            return NotFound();
        }

        bool duplicate = await _context.ShopList.AnyAsync(s =>
            s.ID != id &&
            s.Description == shopList.Description);

        if (duplicate)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        existing.Description = shopList.Description;
        existing.Date = shopList.Date;
        existing.Budget = shopList.Budget;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ShopList.AnyAsync(s => s.ID == id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

 
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(
        ShopList shopList)
    {
        if (shopList.ID != 0)
        {
            return BadRequest("O listă nouă trebuie să aibă ID-ul 0.");
        }

        shopList.Description = shopList.Description.Trim();

        if (string.IsNullOrWhiteSpace(shopList.Description))
        {
            return BadRequest("Descrierea este obligatorie.");
        }

        bool duplicate = await _context.ShopList.AnyAsync(s =>
            s.Description == shopList.Description);

        if (duplicate)
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetShopList),
            new { id = shopList.ID },
            shopList);
    }

    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList is null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}