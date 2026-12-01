
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Admission;

public class GetFirstTimePatientAdmissions : IRequest<IResult>
{
}

public class GetFirstTimePatientAdmissionsHandler : IRequestHandler<GetFirstTimePatientAdmissions, IResult>
{
    private readonly IBeaconService _beaconService;

    public GetFirstTimePatientAdmissionsHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(GetFirstTimePatientAdmissions request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var response = await _beaconService.GetFirstTimePatientAdmissionsAsync(today);
        return Results.Ok(response);
    }
}
