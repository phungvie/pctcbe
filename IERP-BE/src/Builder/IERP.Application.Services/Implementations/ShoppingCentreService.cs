using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;

namespace IERP.Services.Implementations
{
    public class ShoppingCentreService : IShoppingCentreService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<ShoppingCentreService> _logger;

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private IRepository<UserDataPermission> _permissionsRepository => _coreUnitOfWork.GetRepository<UserDataPermission>();

        public ShoppingCentreService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<ShoppingCentreService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<ShoppingCentreDto>> FilterAsync(PagingDto paging, ShoppingCentreFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _shoppingCentreRepository.Query(x => (filterDto.OpeningFromDate == null || filterDto.OpeningFromDate.FromUnixTimeStamp() <= x.OpeningDate)
                                                            && (filterDto.OpeningToDate == null || filterDto.OpeningToDate.FromUnixTimeStamp() >= x.OpeningDate))
                                            .SearchByFields(filterDto.SearchKey, o => o.No, o => o.Name, o => o.Acronym, o => o.ScModel, o => o.Province, o => o.Region).OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var questions = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<ShoppingCentreDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<ShoppingCentreDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<IPagedResult<ShoppingCentreDto>> FilterWithDataPermissionAsync(PagingDto paging, ShoppingCentreFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterWithDataPermissionAsync");

            var queryUserId = filterDto.UserId.HasValue ? filterDto.UserId : _currentSession.UserId;
            var permissions = await _permissionsRepository.Query(x => x.UserId == queryUserId)
                                                          .Select(x => x.ShoppingCentreId)
                                                          .ToListAsync();

            var query = _shoppingCentreRepository.Query(x=> permissions.Contains(x.Id));
            if (filterDto.OpeningFromDate.HasValue)
                query = query.Where(x => filterDto.OpeningFromDate.FromUnixTimeStamp() <= x.OpeningDate);
            if (filterDto.OpeningToDate.HasValue)
                query = query.Where(x => filterDto.OpeningToDate.FromUnixTimeStamp() >= x.OpeningDate);
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, o => o.No, o => o.Name, o => o.Acronym, o => o.ScModel, o => o.Province, o => o.Region);

            var total = await query.CountAsync();
            var questions = await query.OrderByDescending(o => o.CreatedAt)
                                       .PageBy(paging.PageNumber * paging.PageSize, paging.PageSize)
                                       .ToArrayAsync();

            var result = new PagedResult<ShoppingCentreDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<ShoppingCentreDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterWithDataPermissionAsync");
            return result;
        }

        public async Task<ShoppingCentreDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _shoppingCentreRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<ShoppingCentreDto>(rating);
        }

        public async Task<bool> UpdateAsync(ShoppingCentreUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var shoppingCentre = await _shoppingCentreRepository.FindByIdAsync(dto.Id);
            if (shoppingCentre == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            shoppingCentre = _mapper.Map(dto, shoppingCentre);
            await _shoppingCentreRepository.UpdateAsync(shoppingCentre);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
