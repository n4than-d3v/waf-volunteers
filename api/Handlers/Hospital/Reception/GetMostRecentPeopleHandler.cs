
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Reception;

public class GetMostRecentPeople : IRequest<IResult>
{
}

public class GetMostRecentPeopleHandler : IRequestHandler<GetMostRecentPeople, IResult>
{
    private readonly IBeaconService _beaconService;

    public GetMostRecentPeopleHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(GetMostRecentPeople request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var admissions = await _beaconService.GetPatientAdmissionsAsync(today);
        var payments = await _beaconService.GetReceptionPaymentsAsync(today);

        var response = new BeaconRecentPeopleResults
        {
            total = 0,
            results = []
        };

        var distinctPeople = admissions.results.Select(a => a.references[0].entity)
            .Concat(payments.results.Select(p => p.references[0].entity))
            .GroupBy(p => p.id)
            .Select(g => g.First());

        foreach (var person in distinctPeople)
        {
            response.results.Add(new BeaconRecentPeopleResults.Result
            {
                entity = person,
                admissions = [.. admissions.results.Where(a => a.references[0].entity.id == person.id).Select(a => a.entity)],
                payments = [.. payments.results.Where(p => p.references[0].entity.id == person.id).Select(p => p.entity)]
            });
        }

        response.results = [.. response.results.OrderByDescending(r => r.admissions.FirstOrDefault()?.created_at ?? r.payments.FirstOrDefault()?.created_at)];

        return Results.Ok(response);
    }
}

