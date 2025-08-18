namespace IERP.Application.Dtos.Common.Inputs
{
    public class RoleCreateDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public Guid? SystemId { get; set; }

        public Guid? CompanyId { get; set; }

    }
}
