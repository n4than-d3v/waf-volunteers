using Api.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Graph.Models;
using static Api.Services.BeaconService;
using static Api.Services.BeaconService.BeaconVolunteersFilterResults;

namespace Api.Services;

public interface IBeaconService
{
    Task<bool> UpdateActiveVolunteerAsync(int beaconId, UpdateBeaconInfo beaconInfo);
    Task<BeaconVolunteersFilterResults> GetActiveVolunteersAsync();
    Task<BeaconVolunteersFilterResults> GetFormerVolunteersAsync();
    Task<BeaconPatientAdmissionsFilterResults> GetPatientAdmissionsAsync(DateTime after);
    Task<BeaconPatientAdmissionsFilterResults> GetFirstTimePatientAdmissionsAsync(DateTime after);
    Task<BeaconReceptionPaymentsFilterResults> GetReceptionPaymentsAsync(DateTime after);
    Task<BeaconReceptionPaymentsFilterResults> GetFirstTimeReceptionPaymentsAsync(DateTime after);
    Task<BeaconSearchPeopleResults> SearchPeople(string text);
    Task UpdatePatientDispositionAsync(int id, BeaconDisposition disposition);
    Task UpdatePatientReferenceAsync(int id, string reference);
    Task UpdatePatientSpeciesAsync(int id, string species);
    Task<bool> AdmitPatient(AdmitPatientCommand command);
    Task<bool> AdmitFirstTimePatient(int id, AdmitPatientCommand command);
    Task<bool> TakePayment(TakePaymentCommand command);
    Task<bool> TakeFirstTimePayment(int id, TakePaymentCommand command);
}

public partial class BeaconService : IBeaconService
{
    private static readonly DateTime _live = new(2026, 02, 09, 00, 00, 00);

    private readonly HttpClient _client;
    private readonly BeaconSettings _settings;

    public BeaconService(IOptions<BeaconSettings> settings)
    {
        _settings = settings.Value;
        _client = new()
        {
            BaseAddress = new Uri($"https://api.beaconcrm.org/v1/account/{_settings.AccountId}/")
        };
        _client.DefaultRequestHeaders.Add("Beacon-Application", "developer_api");
        _client.DefaultRequestHeaders.Authorization = new("Bearer", _settings.ApiKey);
    }

    public async Task<bool> UpdateActiveVolunteerAsync(int beaconId, UpdateBeaconInfo beaconInfo)
    {
#if DEBUG
        return true;
#endif

        var payload = JsonContent.Create(beaconInfo);
        var response = await _client.PatchAsync($"entity/person/{beaconId}", payload);
        return response.IsSuccessStatusCode;
    }

    public async Task<BeaconVolunteersFilterResults> GetActiveVolunteersAsync()
    {
        var payload = JsonContent.Create(BeaconVolunteersFilterRequest.ActiveVolunteers);
        return await FilterVolunteersAsync(payload);
    }

    public async Task<BeaconVolunteersFilterResults> GetFormerVolunteersAsync()
    {
        var payload = JsonContent.Create(BeaconVolunteersFilterRequest.FormerVolunteers);
        return await FilterVolunteersAsync(payload);
    }

    private async Task<BeaconVolunteersFilterResults> FilterVolunteersAsync(JsonContent payload)
    {
        var allResults = new BeaconVolunteersFilterResults
        {
            total = 0,
            results = []
        };
        bool running = true;
        int page = 1;
        while (running)
        {
            var response = await _client.PostAsync($"entities/person/filter?page={page}&per_page=200&sort_by=created_at&sort_direction=asc", payload);
            var results = await response.Content.ReadFromJsonAsync<BeaconVolunteersFilterResults>();
            running = results.results.Count != 0;
            allResults.total += results.results.Count;
            allResults.results.AddRange(results.results);
            page++;
        }
        return allResults;
    }

    public async Task<BeaconPatientAdmissionsFilterResults> GetPatientAdmissionsAsync(DateTime after)
    {
        var allResults = new BeaconPatientAdmissionsFilterResults
        {
            total = 0,
            results = []
        };
        bool running = true;
        int page = 1;
        while (running)
        {
            var response = await _client.GetAsync($"entities/c_patient_admissions?page={page}&per_page=20&sort_by=created_at&sort_direction=desc");
            var results = await response.Content.ReadFromJsonAsync<BeaconPatientAdmissionsFilterResults>();
            var relevant = results.results.Where(x =>
                after <= x.entity.created_at &&
                _live <= x.entity.created_at && (
                (!string.IsNullOrWhiteSpace(x.entity.c_specific_animal)) ||
                (!string.IsNullOrWhiteSpace(x.entity.c_other_animal)) ||
                x.entity.c_animal.Any(y => y != "N/A"))
            ).ToList();
            running = !(results.results.Any(x => x.entity.created_at < after) || results.results.Count == 0);
            allResults.total += relevant.Count;
            allResults.results.AddRange(relevant);
            page++;
        }
        return allResults;
    }

    public async Task<BeaconReceptionPaymentsFilterResults> GetReceptionPaymentsAsync(DateTime after)
    {
        var allResults = new BeaconReceptionPaymentsFilterResults
        {
            total = 0,
            results = []
        };
        bool running = true;
        int page = 1;
        while (running)
        {
            var response = await _client.GetAsync($"entities/c_reception_payments?page={page}&per_page=20&sort_by=created_at&sort_direction=desc");
            var results = await response.Content.ReadFromJsonAsync<BeaconReceptionPaymentsFilterResults>();
            var relevant = results.results.Where(x =>
                after <= x.entity.created_at &&
                _live <= x.entity.created_at && (
                    x.entity.c_payment_method != null &&
                    x.entity.c_payment_method.Length != 0
                )
            ).ToList();
            running = !(results.results.Any(x => x.entity.created_at < after) || results.results.Count == 0);
            allResults.total += relevant.Count;
            allResults.results.AddRange(relevant);
            page++;
        }
        return allResults;
    }

    public async Task<bool> TakePayment(TakePaymentCommand command)
    {
        var response = await _client.PostAsJsonAsync($"entity/c_reception_payments", command);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> TakeFirstTimePayment(int id, TakePaymentCommand command)
    {
        var response = await _client.PatchAsJsonAsync($"entity/c_reception_payments/{id}", command);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> AdmitPatient(AdmitPatientCommand command)
    {
        var response = await _client.PostAsJsonAsync($"entity/c_patient_admissions", command);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> AdmitFirstTimePatient(int id, AdmitPatientCommand command)
    {
        var response = await _client.PatchAsJsonAsync($"entity/c_patient_admissions/{id}", command);
        return response.IsSuccessStatusCode;
    }

    public async Task<BeaconPatientAdmissionsFilterResults> GetFirstTimePatientAdmissionsAsync(DateTime after)
    {
        var allResults = new BeaconPatientAdmissionsFilterResults
        {
            total = 0,
            results = []
        };
        bool running = true;
        int page = 1;
        while (running)
        {
            var response = await _client.GetAsync($"entities/c_patient_admissions?page={page}&per_page=20&sort_by=created_at&sort_direction=desc");
            var results = await response.Content.ReadFromJsonAsync<BeaconPatientAdmissionsFilterResults>();
            var relevant = results.results.Where(x =>
                after <= x.entity.created_at &&
                _live <= x.entity.created_at &&
                (
                    x.entity.c_animal == null ||
                    x.entity.c_animal.Count == 0 ||
                    x.entity.c_animal.All(y => y == "N/A")
                )
            ).ToList();
            running = !(results.results.Any(x => x.entity.created_at < after) || results.results.Count == 0);
            allResults.total += relevant.Count;
            allResults.results.AddRange(relevant);
            page++;
        }
        return allResults;
    }

    public async Task<BeaconReceptionPaymentsFilterResults> GetFirstTimeReceptionPaymentsAsync(DateTime after)
    {
        var allResults = new BeaconReceptionPaymentsFilterResults
        {
            total = 0,
            results = []
        };
        bool running = true;
        int page = 1;
        while (running)
        {
            var response = await _client.GetAsync($"entities/c_reception_payments?page={page}&per_page=20&sort_by=created_at&sort_direction=desc");
            var results = await response.Content.ReadFromJsonAsync<BeaconReceptionPaymentsFilterResults>();
            var relevant = results.results.Where(x =>
                after <= x.entity.created_at &&
                _live <= x.entity.created_at && (
                    x.entity.c_payment_method == null ||
                    x.entity.c_payment_method.Length == 0
                )
            ).ToList();
            running = !(results.results.Any(x => x.entity.created_at < after) || results.results.Count == 0);
            allResults.total += relevant.Count;
            allResults.results.AddRange(relevant);
            page++;
        }
        return allResults;
    }

    public async Task<BeaconSearchPeopleResults> SearchPeople(string text)
    {
        var response = await _client.PostAsJsonAsync($"entities/person/filter?page=1&per_page=10&sort_by=created_at&sort_direction=desc", new SearchPeopleRequest
        {
            filter_strictness = "any",
            filter_conditions = [
                new SearchPeopleRequest.FilterCondition
                {
                    field = "name.full",
                    @operator = "contains",
                    value = text
                },
                new SearchPeopleRequest.FilterCondition
                {
                    field = "address.address_line_one",
                    @operator = "contains",
                    value = text
                },
                new SearchPeopleRequest.FilterCondition
                {
                    field = "address.address_line_two",
                    @operator = "contains",
                    value = text
                },
                new SearchPeopleRequest.FilterCondition
                {
                    field = "address.postal_code",
                    @operator = "contains",
                    value = text
                }
            ]
        });

        return await response.Content.ReadFromJsonAsync<BeaconSearchPeopleResults>();
    }

    public class SearchPeopleRequest
    {
        public FilterCondition[] filter_conditions { get; set; }
        public string filter_strictness { get; set; }

        public class FilterCondition
        {
            public string field { get; set; }
            public string @operator { get; set; }
            public object value { get; set; }
        }
    }

    public async Task UpdatePatientReferenceAsync(int id, string reference)
    {
#if DEBUG
        return;
#endif

        try
        {
            await _client.PatchAsJsonAsync($"entity/c_patient_admissions/{id}", new
            {
                c_id_number = reference
            });
        }
        catch
        {
        }
    }

    public async Task UpdatePatientSpeciesAsync(int id, string species)
    {
#if DEBUG
        return;
#endif

        try
        {
            await _client.PatchAsJsonAsync($"entity/c_patient_admissions/{id}", new
            {
                c_specific_animal = species
            });
        }
        catch
        {
        }
    }

    public async Task UpdatePatientDispositionAsync(int id, BeaconDisposition disposition)
    {
#if DEBUG
        return;
#endif

        try
        {
            string dispositionString = "";
            if (disposition == BeaconDisposition.Released) dispositionString = "Released";
            else if (disposition == BeaconDisposition.PTS) dispositionString = "PTS";
            else if (disposition == BeaconDisposition.Died) dispositionString = "Died";
            else if (disposition == BeaconDisposition.Transfer) dispositionString = "Transfer";

            await _client.PatchAsJsonAsync($"entity/c_patient_admissions/{id}", new
            {
                c_date_of_final_outcome = DateTime.Now,
                c_final_outcome = new List<string> { dispositionString }
            });
        }
        catch
        {
        }
    }

    public enum BeaconDisposition
    {
        Released, PTS, Died, Transfer
    }
}
