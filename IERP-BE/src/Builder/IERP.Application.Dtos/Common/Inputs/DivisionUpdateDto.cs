
namespace IERP.Application.Dtos.Common.Inputs
{
    public class DivisionUpdateDto
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
