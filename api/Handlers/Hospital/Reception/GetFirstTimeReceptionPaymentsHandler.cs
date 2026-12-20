
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Reception;

public class GetFirstTimeReceptionPayments : IRequest<IResult>
{
}

public class GetFirstTimeReceptionPaymentsHandler : IRequestHandler<GetFirstTimeReceptionPayments, IResult>
{
    private readonly IBeaconService _beaconService;

    public GetFirstTimeReceptionPaymentsHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(GetFirstTimeReceptionPayments request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var response = await _beaconService.GetFirstTimeReceptionPaymentsAsync(today);
        return Results.Ok(response);
    }
}
