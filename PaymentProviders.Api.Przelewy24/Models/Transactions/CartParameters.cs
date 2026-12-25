using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Cart parameters</summary>
public class CartParameters
{
    /// <summary>Store ID in the partner's system.</summary>
    [JsonProperty("sellerId")]
    public string? SellerId { get; set; }

    /// <summary>Store category</summary>
    [JsonProperty("sellerCategory")]
    public string? SellerCategory { get; set; }

    /// <summary>Product name Required for the PayPal payment method</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Product description Required for the PayPal payment method</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Product quantity Required for the PayPal payment method</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Product price Required for the PayPal payment method</summary>
    [JsonProperty("price")]
    public long? Price { get; set; }

    /// <summary>Product number Required for the PayPal payment method</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }
}
