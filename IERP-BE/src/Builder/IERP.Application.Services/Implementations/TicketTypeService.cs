using AutoMapper;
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
using IERP.Core.Entities.Main;

namespace IERP.Services.Implementations
{
    public class TicketTypeService : ITicketTypeService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<TicketTypeService> _logger;

        private IRepository<AN03Detail> _ticketRepository => _coreUnitOfWork.GetRepository<AN03Detail>();

        public TicketTypeService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<TicketTypeService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<TicketTypeDto>> FilterAsync(PagingDto paging)
        {
            var query = _ticketRepository.Query(o => o.IsDeleted == false)
                                       .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var tickets = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<TicketTypeDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<TicketTypeDto[]>(tickets),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };
            return result;
        }

        public async Task<TicketTypeDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var ticket = await _ticketRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (ticket == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<TicketTypeDto>(ticket);
        }

        public async Task<bool> CreateAsync(TicketCreateDto dto)
        {
            var ticket = _mapper.Map<AN03Detail>(dto);
            await _ticketRepository.InsertAsync(ticket);
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(TicketUpdateDto dto)
        {
            var ticket = await _ticketRepository.FindByIdAsync(dto.Id);
            if (ticket == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            ticket = _mapper.Map(dto, ticket);
            await _ticketRepository.UpdateAsync(ticket);

            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            var ticket = await _ticketRepository.FindByIdAsync(dto.Id);
            if (ticket == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _ticketRepository.DeleteAsync(ticket);

            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
