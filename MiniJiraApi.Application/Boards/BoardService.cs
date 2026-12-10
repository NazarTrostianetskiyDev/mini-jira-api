using Microsoft.EntityFrameworkCore;
using MiniJiraApi.Application.Abstractions.Authentication;
using MiniJiraApi.Application.Abstractions.Persistence;
using MiniJiraApi.Domain.Entities;

namespace MiniJiraApi.Application.Boards;

public sealed class BoardService
{
    private readonly IAppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public BoardService(IAppDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<BoardDto>> GetUserBoardsAsync(CancellationToken cancellationToken)
    {
        Guid ownerId = _currentUser.GetUserId();
        
        return await _dbContext.Boards
            .AsNoTracking()
            .Where(board => board.OwnerId == ownerId)
            .Select(board => new BoardDto(
                board.Id,
                board.Title,
                board.Description,
                board.OwnerId))
            .ToListAsync(cancellationToken);
    }

    public async Task<Guid> CreateBoardAsync(CreateBoardRequestDto request, CancellationToken cancellationToken)
    {
        Guid ownerId = _currentUser.GetUserId();
        
        var board = Board.Create(
            request.Title,
            ownerId,
            request.Description);

        await _dbContext.Boards.AddAsync(board, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return board.Id;
    }
}