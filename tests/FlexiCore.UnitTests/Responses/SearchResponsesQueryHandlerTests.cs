using FlexiCore.Application.Interfaces;
using FlexiCore.Application.Responses.Queries;
using FlexiCore.Domain.Entities;
using Moq;

namespace FlexiCore.UnitTests.Responses;

public class SearchResponsesQueryHandlerTests
{
    private readonly Mock<IResponseRepository> _responseRepoMock = new();
    private readonly SearchResponsesQueryHandler _handler;

    public SearchResponsesQueryHandlerTests()
    {
        _handler = new SearchResponsesQueryHandler(_responseRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsMatchingResponses()
    {
        var matches = new List<FormResponse>
        {
            new() { Id = "r1", Data = new() { { "name", "Alice" } } },
            new() { Id = "r2", Data = new() { { "name", "Alicia" } } },
        };
        _responseRepoMock.Setup(r => r.SearchAsync("tenant1", "form1", "name", "Ali"))
            .ReturnsAsync(matches);

        var result = await _handler.Handle(
            new SearchResponsesQuery("tenant1", "form1", "name", "Ali"),
            CancellationToken.None);

        Assert.Equal(2, result.Count);
        _responseRepoMock.Verify(r => r.SearchAsync("tenant1", "form1", "name", "Ali"), Times.Once);
    }

    [Fact]
    public async Task Handle_NoMatches_ReturnsEmptyList()
    {
        _responseRepoMock.Setup(r => r.SearchAsync("tenant1", "form1", "name", "XYZ"))
            .ReturnsAsync([]);

        var result = await _handler.Handle(
            new SearchResponsesQuery("tenant1", "form1", "name", "XYZ"),
            CancellationToken.None);

        Assert.Empty(result);
    }
}
