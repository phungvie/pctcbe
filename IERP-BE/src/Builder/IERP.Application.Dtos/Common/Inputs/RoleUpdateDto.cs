namespace IERP.Application.Dtos.Common.Inputs
{
    public class RoleUpdateDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public Guid? SystemId { get; set; }

        public Guid? CompanyId { get; set; }
    }
}
