namespace IERP.Application.Dtos.Account
{
    public class UserGroupResultDto
    {
        public Guid Id { get; set; }

        public long? CreatedAt { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsAdmin { get; set; }

        public int NumberOfChildren { get; set; }
    }
}
