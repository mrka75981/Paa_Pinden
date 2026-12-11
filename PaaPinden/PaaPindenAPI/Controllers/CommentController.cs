using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaaPindenAPI.Repositories;
using Shared.DTOs;
using Shared.Models;

namespace PaaPindenAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentController : ControllerBase
{
    private readonly ICommentRepository _commentRepository;
    private readonly IKnittingPostRepository _knittingPostRepository;
    private readonly UserManager<User> _userManager;
    private readonly string? loggedUserId;

    public CommentController(ICommentRepository commentRepository, IKnittingPostRepository knittingPostRepository, UserManager<User> userManager)
    {
        _commentRepository = commentRepository;
        _knittingPostRepository = knittingPostRepository;
        _userManager = userManager;
        loggedUserId = _userManager.GetUserId(User);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateCommentAsync(CommentDTO commentDTO)
    {
        var knittingPost = await _knittingPostRepository.GetKnittingPostAsync(commentDTO.CommentKnittingPostId);

        Comment comment = new Comment()
        {
            TimeStamp = commentDTO.TimeStamp,
            Text = commentDTO.Text,
            UserId = commentDTO.UserId,
            CommentKnittingPostId = commentDTO.CommentKnittingPostId
        };

        await _commentRepository.CreateCommentAsync(comment, loggedUserId);
        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAllPostCommentsAsync(int id)
    {
        var comments = await _commentRepository.GetAllPostCommentsAsync(id);
        return Ok(comments);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> UpdateCommentAsync(CommentDTO commentDTO)
    {
        Comment comment = new Comment()
        {
            Id = commentDTO.Id,
            Text = commentDTO.Text
        };

        await _commentRepository.UpdateCommentAsync(comment, loggedUserId);
            return Ok();
    }
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCommentAsync(int id)
    {
        await _commentRepository.DeleteCommentAsync(id, loggedUserId);
        return Ok();
    }
}

