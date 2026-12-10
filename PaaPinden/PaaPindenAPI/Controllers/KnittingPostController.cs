using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;
using Shared.Models;
using PaaPindenAPI.Repositories;

namespace PaaPindenAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KnittingPostController : ControllerBase
    {
        private readonly IKnittingPostRepository _knittingPostRepository;

        public KnittingPostController(IKnittingPostRepository knittingPostRepository)
        {
            _knittingPostRepository = knittingPostRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateKnittingPost(KnittingPostDTO knittingPostDTO)
        {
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

        [HttpPut]
        public async Task<IActionResult> UpdateKnittingPostAsync(KnittingPostDTO knittingPostDTO)
        {
            KnittingPost knittingPost = new KnittingPost
            {
                Id = knittingPostDTO.Id,
                KnittingPostContent = knittingPostDTO.KnittingPostContent,
                Title = knittingPostDTO.Title
            };

            await _knittingPostRepository.UpdateKnittingPostAsync(knittingPost);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKnittingPostAsync(int id)
        {
            await _knittingPostRepository.DeleteKnittingPostAsync(id);
            return Ok();
        }
    }
}
