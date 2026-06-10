using MangaWorkflow.Entities.HuyNQ.Models;
using MangaWorkflow.Services.HuyNQ;
using MangaWorkflow.Services.HuyNQ.DTOs.Chapter;
using Mapster;

namespace MangaWorkflow.GraphQLAPIWebApp.HuyNQ.GraphQLs;

public class Mutations
{
    private readonly IChapterHuyNqService _chapterHuyNqService;

    public Mutations(IChapterHuyNqService chapterHuyNqService) => _chapterHuyNqService = chapterHuyNqService;

    public async Task<int> CreateAsync(ChapterCreateRequest request)
        => await _chapterHuyNqService.CreateAsync(request);

    public async Task<int> UpdateAsync(int id, ChapterUpdateRequest request)
        => await _chapterHuyNqService.UpdateAsync(id, request);

    public async Task<bool> DeleteAsync(int id)
        => await _chapterHuyNqService.DeleteAsync(id);
}
