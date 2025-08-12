
namespace IERP.Application.Dtos.Common.Inputs
{
    public class DepartmentCreateDto
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public Guid CompanyId { get; set; }
    }
}
