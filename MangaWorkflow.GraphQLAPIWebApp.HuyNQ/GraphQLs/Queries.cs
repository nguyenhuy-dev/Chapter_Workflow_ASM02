using HotChocolate.Authorization;
using MangaWorkflow.Entities.HuyNQ.Models;
using MangaWorkflow.GraphQLAPIWebApp.HuyNQ.Commons;
using MangaWorkflow.Services.HuyNQ;
using MangaWorkflow.Services.HuyNQ.DTOs.Chapter;

namespace MangaWorkflow.GraphQLAPIWebApp.HuyNQ.GraphQLs;

public class Queries
{
    private readonly IChapterHuyNqService _chapterHuyNqService;

    public Queries(IChapterHuyNqService chapterHuyNqService) => _chapterHuyNqService = chapterHuyNqService;

    [Authorize]
    public async Task<List<ChapterHuyNq>> GetAllAsync()
        => await _chapterHuyNqService.GetAllAsync() ?? throw new Exception("No data found");

    [Authorize(Roles = new[] { "1", "2" })]
    public async Task<ChapterGetByIdResponse> GetByIdAsync(int id)
        => await _chapterHuyNqService.GetByIdAsync(id)
            ?? throw new Exception($"No data found for id: {id}");

    [Authorize]
    public async Task<List<ChapterHuyNq>> SearchAsync(ChapterSearchRequest request)
    {
        ValidationHelper.Validate(request);
        return await _chapterHuyNqService.SearchAsync(request) ?? throw new Exception("No data found");
    }
}
