
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Admission;

public class SearchPeople : IRequest<IResult>
{
    public string Text { get; set; }
}

public class SearchPeopleHandler : IRequestHandler<SearchPeople, IResult>
{
    private readonly IBeaconService _beaconService;

    public SearchPeopleHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(SearchPeople request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return Results.Ok(new BeaconSearchPeopleResults
            {
                total = 0,
                results = []
            });
        }

        var response = await _beaconService.SearchPeople(request.Text);

        if (response.results != null)
        {
            response.results = [.. response.results
                .OrderBy(x => x.entity?.name?.first)
                .ThenBy(x => x.entity?.name?.last)
                .ThenBy(x => x.entity.name.prefix)
            ];
        }

        return Results.Ok(response);
    }
}
