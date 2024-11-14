using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Interfaces;
using IERP.Common.Dependency;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Runtime;

namespace IERP.Application.Infrastructure.Filters
{
    public class UserAcitve : ActionFilterAttribute, IActionFilter
    {
        private readonly IUserService _userService;

        private static readonly IdentityOptions _identityOptions = SingletonDependency<IOptions<IdentityOptions>>.Instance.Value;

        public UserAcitve(IUserService userService)
        {
            _userService = userService;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var checkUserActive = _userService.CheckUserActive();
            if (!checkUserActive.IsActive)
                throw new BusinessException("User inactive!", AppErrorCode.USER_IS_NOT_ACTIVE);

            var isChangePassUrl = context.HttpContext.Request.Path.Value.StartsWith("/api/account/change-password");
            if (!isChangePassUrl && checkUserActive.HasRequireChangePassword == true && (DateTime.Now.Date - checkUserActive.RequireChangePasswordDate?.Date)?.Days > _identityOptions.MaxExpiredDays)
            {
                throw new BusinessException($"User locked out for not changing default password for {_identityOptions.MaxExpiredDays} days!",
                    AppErrorCode.USER_IS_LOCKED_BY_PASSWORD_EXPIRED,
                    _identityOptions.MaxExpiredDays);
            }
            base.OnActionExecuting(context);
        }
    }
}
