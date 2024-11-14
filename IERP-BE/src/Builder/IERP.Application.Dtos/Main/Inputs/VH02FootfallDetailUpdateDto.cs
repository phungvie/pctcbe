namespace IERP.Application.Dtos.Main.Inputs
{
    public class VH02FootfallDetailUpdateDto
    {

        public Guid Id { get; set; }

        public long Date { get; set; }

        public Guid ShoppingCentreId { get; set; }

        public int TotalCustomerQty { get; set; }

        public int? EntertainmentCustomerQty { get; set; }

        public int? ObservatoryCustomerQty { get; set; }
    }
}
