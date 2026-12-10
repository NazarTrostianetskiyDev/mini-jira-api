using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniJiraApi.Application.Boards;

namespace MiniJiraApi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/boards")]
public sealed class BoardsController : ControllerBase
{
    private readonly BoardService _boardService;

    public BoardsController(BoardService boardService)
    {
        _boardService = boardService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BoardDto>>> GetAll(CancellationToken cancellationToken)
    {
        var boards = await _boardService.GetUserBoardsAsync(cancellationToken);

        return Ok(boards);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateBoard(CreateBoardRequestDto request,
        CancellationToken cancellationToken)
    {
        var createdBoardId = await _boardService.CreateBoardAsync(request, cancellationToken);
        
        return Ok(createdBoardId);
    }
}