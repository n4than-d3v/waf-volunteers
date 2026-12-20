
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Reception;

public class AdmitPatient : IRequest<IResult>
{
    public bool HasVisitedBefore { get; set; }
    public int FirstTimeAdmissionId { get; set; }

    public int PersonId { get; set; }
    public string Species { get; set; }
    public List<string> Reasons { get; set; }
    public FoundAtEnum FoundAt { get; set; }
    public string? FoundElsewhere { get; set; }

    public bool IsRescue { get; set; }
    public string? RescueName { get; set; }
    public string? RescueNumber { get; set; }
    public string? RescueLocation { get; set; }

    public string InitialLocation { get; set; }

    public int Count { get; set; } = 1;

    public enum FoundAtEnum
    {
        Home = 1,
        Elsewhere = 2
    }
}

public class AdmitPatientHandler : IRequestHandler<AdmitPatient, IResult>
{
    private readonly IBeaconService _beaconService;

    public AdmitPatientHandler(IBeaconService beaconService)
    {
        _beaconService = beaconService;
    }

    public async Task<IResult> Handle(AdmitPatient request, CancellationToken cancellationToken)
    {
        bool success;

        var command = new AdmitPatientCommand();

        bool foundAtHome = request.FoundAt == AdmitPatient.FoundAtEnum.Home;

        command.c_person = [request.PersonId];
        command.c_animal = [request.Species];
        command.c_submission_date = DateTime.UtcNow.ToString("yyyy-MM-dd");
        command.c_animal_found_at_different_address = [foundAtHome ? "No" : "Yes"];
        command.c_reason_for_admission = request.Reasons;
        command.c_arrival_cage_pod = [request.InitialLocation];

        if (request.IsRescue)
        {
            command.c_rescue = request.IsRescue;
            command.c_alternative_address = $"{request.RescueName} - {request.RescueNumber} - {request.RescueLocation}";
        }
        else if (foundAtHome)
        {
            command.c_alternative_address = string.Empty;
        }
        else
        {
            command.c_alternative_address = request.FoundElsewhere;
        }

        if (request.HasVisitedBefore)
        {
            success = await _beaconService.AdmitPatient(command);
        }
        else
        {
            success = await _beaconService.AdmitFirstTimePatient(request.FirstTimeAdmissionId, command);
        }

        for (int i = 2; i <= request.Count; i++)
        {
            success = await _beaconService.AdmitPatient(command);
        }

        if (success) return Results.NoContent();
        return Results.BadRequest();
    }
}
