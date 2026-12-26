namespace WasteCollection.Domain.DTOs
{
    public class WasteTypeDTO
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public decimal BasePricePerKg { get; set; }
    }
}
