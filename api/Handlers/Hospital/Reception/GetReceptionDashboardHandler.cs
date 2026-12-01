
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Admission;

public class GetReceptionDashboard : IRequest<IResult>
{
}

public class GetReceptionDashboardHandler : IRequestHandler<GetReceptionDashboard, IResult>
{
    private readonly IBeaconService _beaconService;

    public GetReceptionDashboardHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(GetReceptionDashboard request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var admissions = await _beaconService.GetPatientAdmissionsAsync(today);
        var payments = await _beaconService.GetReceptionPaymentsAsync(today);
        var response = new ReceptionDashboard(admissions, payments);
        return Results.Ok(response);
    }

    public record ReceptionDashboard(
        BeaconPatientAdmissionsFilterResults Admissions,
        BeaconReceptionPaymentsFilterResults Payments
    );
}

