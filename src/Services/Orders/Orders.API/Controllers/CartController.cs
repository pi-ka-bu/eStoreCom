using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Orders.Application.DTOs;

namespace Orders.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CartController : ControllerBase
{

    private static readonly List<CartItemDto> _cartItems = new();



    [HttpGet]
    public ActionResult<IEnumerable<CartItemDto>> GetCart()
    {
        return Ok(_cartItems);
    }



    [HttpPost("add")]
    public ActionResult<CartItemDto> AddToCart(AddCartItemRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingItem = _cartItems.FirstOrDefault(item => item.ProductId == request.ProductId);

        if (existingItem != null)
        {

            existingItem.Quantity += request.Quantity;
            existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
            return Ok(existingItem);
        }
        else
        {

            var cartItem = new CartItemDto
            {
                Id = _cartItems.Count > 0 ? _cartItems.Max(item => item.Id) + 1 : 1,
                ProductId = request.ProductId,
                ProductName = $"Product {request.ProductId}", // In real implementation, this would come from Catalog service
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                Currency = request.Currency,
                TotalPrice = request.Quantity * request.UnitPrice
            };

            _cartItems.Add(cartItem);
            return CreatedAtAction(nameof(GetCart), new { id = cartItem.Id }, cartItem);
        }
    }



    [HttpPut("{productId}")]
    public ActionResult<CartItemDto> UpdateCartItem(int productId, UpdateCartItemRequest request)
    {
        var cartItem = _cartItems.FirstOrDefault(item => item.ProductId == productId);

        if (cartItem == null)
            return NotFound($"Cart item with ProductId {productId} not found");

        cartItem.Quantity = request.Quantity;
        cartItem.TotalPrice = cartItem.Quantity * cartItem.UnitPrice;

        return Ok(cartItem);
    }



    [HttpDelete("{productId}")]
    public ActionResult RemoveFromCart(int productId)
    {
        var cartItem = _cartItems.FirstOrDefault(item => item.ProductId == productId);

        if (cartItem == null)
            return NotFound($"Cart item with ProductId {productId} not found");

        _cartItems.Remove(cartItem);
        return NoContent();
    }



    [HttpDelete]
    public ActionResult ClearCart()
    {
        _cartItems.Clear();
        return NoContent();
    }
}

public class AddCartItemRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Required]
    [StringLength(3)]
    public string Currency { get; set; } = "USD";
}

public class UpdateCartItemRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}


