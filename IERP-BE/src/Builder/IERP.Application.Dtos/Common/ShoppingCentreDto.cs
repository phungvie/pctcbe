using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class ShoppingCentreDto
    {
        public Guid Id { get; set; }

        public string? No { get; set; }


        public string? Name { get; set; }

        public string? Acronym { get; set; }

        public string? ScModel { get; set; }

        public long? OpeningDate { get; set; }

        public int? OpeningYear { get; set; }



        public string? Province { get; set; }

        public string? Region { get; set; }

    }
}
