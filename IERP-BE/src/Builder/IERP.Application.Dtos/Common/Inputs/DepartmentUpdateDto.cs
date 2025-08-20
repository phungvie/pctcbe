
namespace IERP.Application.Dtos.Common.Inputs
{
    public class DepartmentUpdateDto
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public Guid CompanyId { get; set; }
    }
}
