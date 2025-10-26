
namespace DomainLayer.Models.BasketModule
{
    public class CustomerBasket 
    {
		public string Id { get; set; } = default!; // Created From Client [FrontEnd]
		public ICollection<BasketItem> Items { get; set; } = [];

		public string? clientSecret { get; set; }
		public string? paymentIntentId { get; set; }
		public int? deliveryMethodId { get; set; }
		public decimal? shippingPrice { get; set; }

	}
}
