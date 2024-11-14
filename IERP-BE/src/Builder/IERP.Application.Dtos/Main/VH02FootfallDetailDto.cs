using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Main
{
    public class VH02FootfallDetailDto
    {
        public Guid Id { get; set; }

        public long? Date { get; set; }

        public ShoppingCentreDto ShoppingCentre { get; set; }

        public int? TotalCustomerQty { get; set; }

        public int? EntertainmentCustomerQty { get; set; }

        public int? ObservatoryCustomerQty { get; set; }

        public DictionaryItemDto Status { get; set; }
    }
}
