using IERP.Application.Dtos.Common;

namespace IERP.Application.Dtos.Account
{
    public class UserDataPermissionDto
    {
        public ShoppingCentreShortDto ShoppingCentre { get; set; }

        public bool IsSelected { get; set; }
    }
}
