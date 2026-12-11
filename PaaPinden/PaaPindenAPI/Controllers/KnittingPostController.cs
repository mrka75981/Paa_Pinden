using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaaPindenAPI.Repositories;
using Shared.DTOs;
using Shared.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaaPindenAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KnittingPostController : ControllerBase
    {
        private readonly IKnittingPostRepository _knittingPostRepository;
        private readonly UserManager<User> _userManager;

        public KnittingPostController(IKnittingPostRepository knittingPostRepository, UserManager<User> userManager)
        {
            _knittingPostRepository = knittingPostRepository;
            _userManager = userManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateKnittingPost(KnittingPostDTO knittingPostDTO)
        {
            string? userId = _userManager.GetUserId(User);
            if (userId != knittingPostDTO.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            KnittingPost knittingPost = new KnittingPost()
            {
                UserId = knittingPostDTO.UserId,
                KnittingPostContent = knittingPostDTO.KnittingPostContent,
                TimeStamp = DateTime.UtcNow,
                Title = knittingPostDTO.Title,
                Comments = null,
                Id = 0
            };
            await _knittingPostRepository.CreateKnittingPostAsync(knittingPost);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKnittingPostAsync(int id)
        {
            var knittingPost = await _knittingPostRepository.GetKnittingPostAsync(id);
            return Ok(knittingPost);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllKnittingPostAsync()
        {
            var knittingPosts = await _knittingPostRepository.GetAllKnittingPostAsync();
            return Ok(knittingPosts);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateKnittingPostAsync(KnittingPostDTO knittingPostDTO)
        {
            string? userId = _userManager.GetUserId(User);
            if (userId != knittingPostDTO.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            KnittingPost knittingPost = new KnittingPost
            {
                Id = knittingPostDTO.Id,
                KnittingPostContent = knittingPostDTO.KnittingPostContent,
                Title = knittingPostDTO.Title
            };

            await _knittingPostRepository.UpdateKnittingPostAsync(knittingPost);
            return Ok();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKnittingPostAsync(int id)
        {
            string? userId = _userManager.GetUserId(User);

            await _knittingPostRepository.DeleteKnittingPostAsync(id, userId);
            return Ok();
        }
    }
}
