namespace E_Commerce.Shared.DTOS.OrderDTOs
{
    public class OrderToReturnDTO
    {
       
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public ICollection<OrderItemDTO> Items { get; set; }
        public AddressDTO Address { get; set; }
        public string DeliveryMethod { get; set; }

        public string PaymentIntentId { get; set; }
        
        public string OrderStatus { get; set; }
        public DateTimeOffset Orderdate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }

        
        
    }
}