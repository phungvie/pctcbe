using Microsoft.AspNetCore.Mvc;
using IERP.Application.Infrastructure.Filters;
using IERP.Common.Enums;

namespace IERP.Application.Infrastructure.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class FeatureAuthorizeAttribute : TypeFilterAttribute
    {
        public FeatureAuthorizeAttribute(string feature, string prefix = "", string suffix = "", params object[] featureRoles)
            : base(typeof(ClaimRequirementFilter))
        {
            var roles = Array.Empty<string>();
            if (featureRoles?.Any() ?? false)
                roles = featureRoles.Select(o => o.ToString()).ToArray();
            else
                roles = Enum.GetValues(typeof(FeatureRole)).Cast<FeatureRole>().Select(o => o.ToString()).ToArray();

            Arguments = new object[] { feature, prefix, suffix, roles };
        }
    }
}
