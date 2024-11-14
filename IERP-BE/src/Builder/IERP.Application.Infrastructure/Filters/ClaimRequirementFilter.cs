using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Identity;

namespace IERP.Application.Infrastructure.Filters
{
    public class ClaimRequirementFilter : IAuthorizationFilter
    {
        public readonly IApiSession _currentUser;


        private readonly IUnitOfWork<AuthDbContext> _authUnitOfWork;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private IRepository<AppUser> _userRepository => _authUnitOfWork.GetRepository<AppUser>();

        private string _featureName { get; set; }

        private string _featureSuffix { get; set; } = string.Empty;

        private string _featurePrefix { get; set; } = string.Empty;

        private string[] _featureRoles { get; set; }

        public ClaimRequirementFilter(
            IUnitOfWork<AuthDbContext> authUnitOfWork,
            IApiSession currentUser,
            IMenoryCacheManager menoryCacheManager,
            string feature,
            string prefix,
            string suffix,
            string[] featureRoles)
        {
            _authUnitOfWork = authUnitOfWork;
            _currentUser = currentUser;
            _menoryCacheManager = menoryCacheManager;
            _featureName = feature;
            _featurePrefix = prefix;
            _featureSuffix = suffix;
            _featureRoles = featureRoles;
        }

        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            if (filterContext != null && (_featureRoles?.Any() ?? false))
            {
                if (filterContext.HttpContext?.User != null)
                {
                    var userId = _currentUser.UserId;
                    bool isError = false;
                    if (userId == null || userId == Guid.Empty)
                        isError = true;
                    if (!isError)
                    {
                        isError = true;
                        var featureName = _featureName;
                        if (!(_featurePrefix.IsNullOrWhiteSpace() && _featureSuffix.IsNullOrWhiteSpace()))
                        {
                            featureName = filterContext.HttpContext.Request.RouteValues[_featureName]?.ToString() ?? string.Empty;
                            featureName = string.Format("{0}{1}{2}", _featurePrefix, featureName, _featureSuffix);
                        }
                        List<string> userRoles = GetUserFeatureRoles(featureName, userId);
                        userRoles?.ForEach(o =>
                        {
                            if (_featureRoles?.Contains(o) ?? false)
                                isError = false;
                        });
                    }
                    if (isError)
                    {
                        filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                        filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Not Authorized";
                        filterContext.Result = new JsonResult("NotAuthorized")
                        {
                            Value = new
                            {
                                Status = "Error",
                                Message = "Invalid Token. User is not allowed with the feature."
                            },
                        };
                    }
                }
            }
        }

        private List<string> GetUserFeatureRoles(string featureName, Guid? userId)
        {
            var featureRoles = _menoryCacheManager.GetFeatureRoles().Where(x => x.FeatureName == featureName).ToList();
            var user = _userRepository.GetFirstOrDefault(x => x.Id == userId);
            var userRoles = featureRoles.Where(o => o.UserGroupId == user.UserGroupId).Select(o => o.FeatureRoles).FirstOrDefault();
            return userRoles?.Split(",")?.ToList() ?? new List<string>();
        }
    }
}
