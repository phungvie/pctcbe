
namespace IERP.Application.Dtos.Common
{
    public class DepartmentDto
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; }

        public int SortOrder { get; set; }
    }
}