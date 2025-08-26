using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Application.Services.Implementations;
using IERP.Common.Dependency;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Runtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace IERP.WebApi.Controllers.Api
{

    [ApiController]
    [Route("api/login")]
    public class LoginKeycloakController : ControllerBase
    {
        private readonly IUserService _userService;

        private readonly ITokenService _tokenService;

        private readonly ICaptchaValidator _captchaValidator;

        private static readonly IdentityOptions _identityOptions = SingletonDependency<IOptions<IdentityOptions>>.Instance.Value;

        private readonly IHttpClientFactory _httpClientFactory;

        private readonly IKeycloakAuthService _keycloakAuthService;

        public LoginKeycloakController(
            //IHttpClientFactory httpClientFactory,
            //IUserService userService,
            //ITokenService tokenService,
            ICaptchaValidator captchaValidator,
            IKeycloakAuthService keycloakAuthService
            )
        {
            //_httpClientFactory = httpClientFactory;
            //_userService = userService;
            //_tokenService = tokenService;
            _captchaValidator = captchaValidator;
            _keycloakAuthService = keycloakAuthService;
        }

        [HttpPost("loginKeycloak")]
        public async Task<BaseResponse<KeycloakTokenResponseDto>> LoginKeyCloakAsync(LoginReqKeyCloakDto loginRequest)
        {
            //if (!await _captchaValidator.IsCaptchaPassedAsync(loginRequest.RecaptchaToken))
            //{
            //    throw new BusinessException("Captcha validation failed", AppErrorCode.CAPTCHA_VALIDATION_FAILED);
            //}

            var tokenResponse = await _keycloakAuthService.GetTokenAsync(
                loginRequest.Username,
                loginRequest.Password
            );

            if (tokenResponse == null)
            {
                throw new BusinessException("Login to Keycloak failed", AppErrorCode.WRONG_USERNAME_OR_PASSWORD);
            }

            return new BaseResponse<KeycloakTokenResponseDto>(tokenResponse, true);
        }

        //[HttpPost("refresh-token")]
        //public async Task<BaseResponse<RefreshTokenDto>> RefreshTokenAsync(RefreshTokenRequest refreshTokenRequest)
        //{
        //    var validateRefreshTokenResponse = await _tokenService.ValidateRefreshTokenAsync(refreshTokenRequest);
        //    if (!validateRefreshTokenResponse.IsSuccess)
        //    {
        //        return new BaseResponse<RefreshTokenDto>()
        //        {
        //            IsSuccess = false,
        //            Error = validateRefreshTokenResponse.Error
        //        };
        //    }
        //    var tokenResponse = await _tokenService.GenerateTokensAsync(validateRefreshTokenResponse.UserId, validateRefreshTokenResponse.TokenInstanceId);
        //    var response = new BaseResponse<RefreshTokenDto>
        //    {
        //        Data = new RefreshTokenDto()
        //        {
        //            AccessToken = tokenResponse.Item1,
        //            RefreshToken = tokenResponse.Item2
        //        },
        //        IsSuccess = true
        //    };
        //    return response;
        //}

        //[Authorize]
        //[HttpPost("logout")]
        //public async Task<BaseResponse<bool>> LogoutAsync()
        //{
        //    var response = new BaseResponse<bool>
        //    {
        //        Data = await _userService.LogoutAsync(),
        //        IsSuccess = true
        //    };
        //    return response;
        //}

        //[Authorize]
        //[HttpGet("info")]
        //[ServiceFilter(typeof(UserAcitve))]
        //public async Task<BaseResponse<AccountInfoDto>> InfoAsync()
        //{
        //    var response = new BaseResponse<AccountInfoDto>
        //    {
        //        Data = await _userService.InfoAsync(),
        //        IsSuccess = true
        //    };
        //    return response;
        //}

        //[Authorize]
        //[HttpPut("update")]
        //[ServiceFilter(typeof(UserAcitve))]
        //public async Task<BaseResponse<bool>> UpdateAsync(AccountUpdateDto dto)
        //{
        //    var response = new BaseResponse<bool>
        //    {
        //        Data = await _userService.UpdateAsync(dto),
        //        IsSuccess = true
        //    };
        //    return response;
        //}

        /// <summary>
        /// Thay đổi mật khẩu người dùng
        /// </summary>
        //[Authorize]
        //[HttpPut("change-password")]
        //public async Task<BaseResponse<bool>> ChangePasswordAsync(UserUpdatePassword dto)
        //{
        //    var response = new BaseResponse<bool>
        //    {
        //        Data = await _userService.ChangePasswordAsync(dto),
        //        IsSuccess = true
        //    };
        //    return response;
        //}
    }
}
