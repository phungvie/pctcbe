
namespace IERP.Application.Dtos.Common
{
    public class DivisionDto
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public Guid DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public int SortOrder { get; set; }
    }
}