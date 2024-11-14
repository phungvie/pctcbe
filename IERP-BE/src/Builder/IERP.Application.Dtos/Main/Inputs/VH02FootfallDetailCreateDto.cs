namespace IERP.Application.Dtos.Main.Inputs
{
    public class VH02FootfallDetailCreateDto
    {
        public long Date { get; set; }

        public Guid ShoppingCentreId { get; set; }

        public int TotalCustomerQty { get; set; }

        public int? EntertainmentCustomerQty { get; set; }

        public int? ObservatoryCustomerQty { get; set; }
    }
}
