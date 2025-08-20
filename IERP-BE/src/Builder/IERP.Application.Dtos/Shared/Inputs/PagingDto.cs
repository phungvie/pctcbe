namespace IERP.Application.Dtos.Shared.Inputs
{
    public class PagingDto
    {
        public int PageNumber { get; set; } = 0;

        public int PageSize { get; set; } = 20;

        public PagingDto()
        {

        }

        public PagingDto(int page, int pageSize)
        {
            PageNumber = page;
            PageSize = pageSize;
        }
    }
}
