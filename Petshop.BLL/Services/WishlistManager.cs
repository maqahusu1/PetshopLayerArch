using Microsoft.AspNetCore.Http;
using Petshop.BLL.Services.Contracts;
using Petshop.BLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.BLL.Services;

public class WishlistManager
{
    private const string WishlistCookieName = "wishlist";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IProductService _productService;

    public WishlistManager(IHttpContextAccessor httpContextAccessor, IProductService productService)
    {
        _httpContextAccessor = httpContextAccessor;
        _productService = productService;
    }

    private List<WishlistCookieItemViewModel> GetWishlistFromCookie()
    {
        var cookie = _httpContextAccessor.HttpContext?.Request.Cookies[WishlistCookieName];
        if (string.IsNullOrEmpty(cookie))
        {
            return new List<WishlistCookieItemViewModel>();
        }
        return System.Text.Json.JsonSerializer.Deserialize<List<WishlistCookieItemViewModel>>(cookie) ?? [];
    }

    public void AddToWishlist(int productId)
    {
        var wishlist = GetWishlistFromCookie();
        var wishlistItem = wishlist.FirstOrDefault(item => item.ProductId == productId);
        if (wishlistItem != null) return;
        wishlist.Add(new WishlistCookieItemViewModel
        {
            ProductId = productId
        });
        
        SaveWishlistToCookie(wishlist);
    }

    public void RemoveFromWishlist(int productId)
    {
        var wishlist = GetWishlistFromCookie();
        var wishlistItem = wishlist.FirstOrDefault(item => item.ProductId == productId);
        if (wishlistItem != null)
        {
            wishlist.Remove(wishlistItem);
            SaveWishlistToCookie(wishlist);
        }
    }
    public async Task<WishlistViewModel> GetWishlistAsync()
    {
        var wishlist = GetWishlistFromCookie();
        var wishlistViewModel = new WishlistViewModel();
        foreach (var item in wishlist)
        {
            var product = await _productService.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                wishlistViewModel.Items.Add(new WishlistItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name!,
                    ImageName = product.CoverImageName!,
                    Price = product.Price
                });
            }
        }
        return wishlistViewModel;
    }



    private void SaveWishlistToCookie(List<ViewModels.WishlistCookieItemViewModel> basket)
    {
        var cookieOptions = new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(1),
            HttpOnly = true,
        };
        var cookieValue = System.Text.Json.JsonSerializer.Serialize(basket);
        _httpContextAccessor.HttpContext?.Response.Cookies.Append(WishlistCookieName, cookieValue, cookieOptions);
    }
}
