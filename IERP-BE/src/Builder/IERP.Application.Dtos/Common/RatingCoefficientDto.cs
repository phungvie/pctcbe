using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class RatingCoefficientDto
    {
        public Guid Id { get; set; }

        public string TargetNo { get; set; }
        public string TargetName { get; set; }
        public double RatingCoefficient { get; set; }
        public DateTime ApplyMonth { get; set; }
    }
}
