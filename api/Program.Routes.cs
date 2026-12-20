using Api.Database.Entities.Hospital.Patients;
using Api.Handlers.Accounts;
using Api.Handlers.Accounts.Admin;
using Api.Handlers.Accounts.Beacon;
using Api.Handlers.Accounts.Info;
using Api.Handlers.Accounts.Reset;
using Api.Handlers.Hospital.Admission;
using Api.Handlers.Hospital.Boards;
using Api.Handlers.Hospital.Exams;
using Api.Handlers.Hospital.HomeCare;
using Api.Handlers.Hospital.Husbandry;
using Api.Handlers.Hospital.Locations;
using Api.Handlers.Hospital.Medications;
using Api.Handlers.Hospital.Patients;
using Api.Handlers.Hospital.Patients.Labs.Blood;
using Api.Handlers.Hospital.Patients.Labs.Faecal;
using Api.Handlers.Hospital.Patients.Notes;
using Api.Handlers.Hospital.Patients.Outcome;
using Api.Handlers.Hospital.Patients.Prescriptions.Instructions;
using Api.Handlers.Hospital.Patients.Prescriptions.Medications;
using Api.Handlers.Hospital.Patients.Rechecks;
using Api.Handlers.Hospital.PatientTypes;
using Api.Handlers.Hospital.Reports;
using Api.Handlers.Hospital.Tasks;
using Api.Handlers.Hospital.Tasks.Concerns;
using Api.Handlers.Hospital.Tasks.Concerns.Reasons;
using Api.Handlers.Hospital.Reception;
using Api.Handlers.Learning.Auxiliary;
using Api.Handlers.Learning.Husbandry;
using Api.Handlers.Notices;
using Api.Handlers.Notices.Interaction;
using Api.Handlers.Rota;
using Api.Handlers.Rota.Misc.Assignments;
using Api.Handlers.Rota.Misc.Assignments.Areas;
using Api.Handlers.Rota.Misc.Assignments.Shifts;
using Api.Handlers.Rota.Misc.Jobs;
using Api.Handlers.Rota.Misc.MissingReasons;
using Api.Handlers.Rota.Misc.Requirements;
using Api.Handlers.Rota.Misc.Times;
using Api.Handlers.Rota.Notify;
using Api.Handlers.Rota.RegularShifts;
using Api.Handlers.Rota.Shifts;
using Api.Handlers.Stock;
using MediatR;
using Newtonsoft.Json;

public partial class Program
{
    private static void RegisterRoutes(RouteGroupBuilder api)
    {
        RegisterAccountRoutes(api);
        RegisterRotaRoutes(api);
        RegisterNotifyRoutes(api);
        RegisterClockingRoutes(api);
        RegisterNoticeRoutes(api);
        RegisterHospitalRoutes(api);
        RegisterStockRoutes(api);
        RegisterAuxDevPlanRoutes(api);
        RegisterHusbandryLearningRoutes(api);
        RegisterReceptionRoutes(api);
    }

    private static void RegisterReceptionRoutes(RouteGroupBuilder api)
    {
        var apiReception = api.MapGroup("/reception");

        apiReception
            .MapGet(
                "/dashboard",
                (IMediator mediator) => mediator.Send(new GetReceptionDashboard())
            )
            .AddNote("Reception views dashboard")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapGet(
                "/people",
                (IMediator mediator, string text) => mediator.Send(new SearchPeople { Text = text })
            )
            .AddNote("Reception searches for a person")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapGet(
                "/recent-people",
                (IMediator mediator) => mediator.Send(new GetMostRecentPeople())
            )
            .AddNote("Reception gets most recent people")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapGet(
                "/merchandise",
                (IMediator mediator) => mediator.Send(new GetMerchandise())
            )
            .AddNote("Reception gets merchandise")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapGet(
                "/first-time-admissions",
                (IMediator mediator) => mediator.Send(new GetFirstTimePatientAdmissions())
            )
            .AddNote("Reception views first time patient admissions")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapGet(
                "/first-time-payments",
                (IMediator mediator) => mediator.Send(new GetFirstTimeReceptionPayments())
            )
            .AddNote("Reception views first time payments")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapPost(
                "/admit-patient",
                (IMediator mediator, AdmitPatient request) => mediator.Send(request)
            )
            .AddNote("Reception admits patient")
            .RequireAuthorization(receptionPolicy);

        apiReception
            .MapPost(
                "/take-payment",
                (IMediator mediator, TakePayment request) => mediator.Send(request)
            )
            .AddNote("Reception takes payment")
            .RequireAuthorization(receptionPolicy);
    }

    private static void RegisterHusbandryLearningRoutes(RouteGroupBuilder api)
    {
        var apiHusbandryLearning = api.MapGroup("/learning");

        apiHusbandryLearning
            .MapGet(
                "/",
                (IMediator mediator) => mediator.Send(new GetHusbandryLearningCategories())
            )
            .AddNote("User views list of learning categories")
            .RequireAuthorization(signedInPolicy);

        apiHusbandryLearning
            .MapPost(
                "/",
                (IMediator mediator, AddHusbandryLearningCategory request) => mediator.Send(request)
            )
            .AddNote("Admin adds a new husbandry learning category")
            .RequireAuthorization(adminPolicy);

        apiHusbandryLearning
            .MapDelete(
                "/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(new RemoveHusbandryLearningCategory { Id = id })
            )
            .AddNote("Admin removes an existing husbandry learning category")
            .RequireAuthorization(adminPolicy);
    }

    private static void RegisterAuxDevPlanRoutes(RouteGroupBuilder api)
    {
        var apiAuxDevPlans = api.MapGroup("/aux-dev-plans");

        apiAuxDevPlans
            .MapGet(
                "/auxiliaries",
                (IMediator mediator) => mediator.Send(new ViewAuxDevPlanLearners())
            )
            .AddNote("Vet views auxiliaries and plan progression")
            .RequireAuthorization(vetPolicy);

        apiAuxDevPlans
            .MapGet("/tasks", (IMediator mediator) => mediator.Send(new GetAuxDevPlanTasks()))
            .AddNote("Vet or aux views tasks and progression")
            .RequireAuthorization(vetOrAuxPolicy);

        apiAuxDevPlans
            .MapPost(
                "/task",
                (IMediator mediator, UpsertAuxDevPlanTask request) => mediator.Send(request)
            )
            .AddNote("Vet creates or edits a task")
            .RequireAuthorization(vetPolicy);

        apiAuxDevPlans
            .MapPost(
                "/witness",
                (IMediator mediator, WitnessAuxDevPlanTaskPerformance request) =>
                    mediator.Send(request)
            )
            .AddNote("Vet witnesses the performance of a task by an aux")
            .RequireAuthorization(vetPolicy);
    }

    private static void RegisterStockRoutes(RouteGroupBuilder api)
    {
        var apiStock = api.MapGroup("/stock");

        apiStock
            .MapPost("/item", (IMediator mediator, AddStockItem request) => mediator.Send(request))
            .AddNote("Vet adds new stock item")
            .RequireAuthorization(vetPolicy);

        apiStock
            .MapPost(
                "/batch",
                (IMediator mediator, AddStockItemBatch request) => mediator.Send(request)
            )
            .AddNote("Vet adds new stock batch")
            .RequireAuthorization(vetPolicy);

        apiStock
            .MapPut(
                "/batch/{id:int}",
                (IMediator mediator, int id, UseStockItemBatch request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet or aux uses batch")
            .RequireAuthorization(vetOrAuxPolicy);

        apiStock
            .MapPut(
                "/usage/{id:int}",
                (IMediator mediator, int id, DisposeStockItemBatchUsage request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet or aux disposes of usage")
            .RequireAuthorization(vetOrAuxPolicy);

        apiStock
            .MapGet("/items", (IMediator mediator) => mediator.Send(new GetStockItems()))
            .AddNote("View stock items")
            .RequireAuthorization(vetOrAuxPolicy);

        apiStock
            .MapGet("/", (IMediator mediator) => mediator.Send(new GetStock()))
            .AddNote("View stock")
            .RequireAuthorization(vetOrAuxPolicy);
    }

    private static void RegisterHospitalRoutes(RouteGroupBuilder api)
    {
        var apiHospital = api.MapGroup("/hospital");

        apiHospital
            .MapGet("/dashboard", (IMediator mediator) => mediator.Send(new GetDashboard()))
            .AddNote("View hospital dashboard")
            .RequireAuthorization(signedInPolicy);

        apiHospital
            .MapPost(
                "/refresh-admissions",
                (IMediator mediator, CheckPatientAdmissions request) => mediator.Send(request)
            )
            .AddNote("Refresh patient admissions");

        var apiHospitalOptions = apiHospital.MapGroup("/options");

        var apiHospitalOptionsExams = apiHospitalOptions.MapGroup("/exams");

        apiHospitalOptionsExams
            .MapGet("/attitudes", (IMediator mediator) => mediator.Send(new GetAttitudes()))
            .AddNote("Get attitude options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsExams
            .MapGet(
                "/body-conditions",
                (IMediator mediator) => mediator.Send(new GetBodyConditions())
            )
            .AddNote("Get body condition options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsExams
            .MapGet("/dehydrations", (IMediator mediator) => mediator.Send(new GetDehydrations()))
            .AddNote("Get dehydration options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsExams
            .MapGet(
                "/mucous-membrane-colours",
                (IMediator mediator) => mediator.Send(new GetMucousMembraneColours())
            )
            .AddNote("Get mucous membrane colour options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsExams
            .MapGet(
                "/mucous-membrane-textures",
                (IMediator mediator) => mediator.Send(new GetMucousMembraneTextures())
            )
            .AddNote("Get mucous membrane texture options")
            .RequireAuthorization(vetOrAuxPolicy);

        var apiHospitalOptionsOutcome = apiHospitalOptions.MapGroup("/outcome");

        apiHospitalOptionsOutcome
            .MapGet(
                "/disposition-reasons",
                (IMediator mediator) => mediator.Send(new GetDispositionReasons())
            )
            .AddNote("Get disposition reason options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsOutcome
            .MapGet("/release-types", (IMediator mediator) => mediator.Send(new GetReleaseTypes()))
            .AddNote("Get release type options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsOutcome
            .MapGet(
                "/transfer-locations",
                (IMediator mediator) => mediator.Send(new GetTransferLocations())
            )
            .AddNote("Get transfer location options")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalOptionsOutcome
            .MapPut(
                "/disposition-reason",
                (IMediator mediator, UpsertDispositionReason request) => mediator.Send(request)
            )
            .AddNote("Update or create disposition reason")
            .RequireAuthorization(vetPolicy);

        apiHospitalOptionsOutcome
            .MapPut(
                "/release-type",
                (IMediator mediator, UpsertReleaseType request) => mediator.Send(request)
            )
            .AddNote("Update or create release type")
            .RequireAuthorization(vetPolicy);

        apiHospitalOptionsOutcome
            .MapPut(
                "/transfer-location",
                (IMediator mediator, UpsertTransferLocation request) => mediator.Send(request)
            )
            .AddNote("Update or create transfer location")
            .RequireAuthorization(vetPolicy);

        var apiHospitalPatient = apiHospital.MapGroup("/patients");

        apiHospitalPatient
            .MapPost(
                "/{id:int}/exam",
                (IMediator mediator, int id, PerformExam request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet performs initial exam")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/{patientId:int}/exam/{examId:int}",
                (IMediator mediator, int patientId, int examId, PerformExam request) =>
                    mediator.Send(request.WithId(patientId, examId))
            )
            .AddNote("Vet updates initial exam")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/vet-only",
                (IMediator mediator, int id, UpdatePatientVetOnlyStatus request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates patient vet only status")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/request-home-care",
                (IMediator mediator, int id, RequireHomeCare request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet requests home care for patient")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/inpatient",
                (IMediator mediator, int id, MarkPatientInCentre request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet clears disposition details")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/ready-for-release",
                (IMediator mediator, int id, MarkPatientReadyForRelease request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet marks patient as ready for release")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/die",
                (IMediator mediator, int id, MarkPatientDead request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet marks patient as dead")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/release-plan",
                (IMediator mediator, int id, UpdatePatientReleasePlan request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates patient release plan")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/release",
                (IMediator mediator, int id, MarkPatientReleased request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet marks patient as released")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/transfer",
                (IMediator mediator, int id, MarkPatientTransferred request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet marks patient as transferred")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/prescriptions/instruction",
                (IMediator mediator, int id, AddInstructionPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Create prescription instruction")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/prescriptions/instruction/{id:int}",
                (IMediator mediator, int id, UpdateInstructionPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Update prescription instruction")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapDelete(
                "/prescriptions/instruction/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(
                        new RemoveInstructionPrescription { PrescriptionInstructionId = id }
                    )
            )
            .AddNote("Remove prescription instruction")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/prescriptions/instruction/{id:int}/administer",
                (IMediator mediator, int id, PerformInstructionPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Administer prescription instruction")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapDelete(
                "/prescriptions/instruction/administration/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(
                        new RemoveInstructionPrescriptionAdministration { AdministrationId = id }
                    )
            )
            .AddNote("Remove prescription instruction administration")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/prescriptions/medication",
                (IMediator mediator, int id, AddMedicationPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Create prescription medication")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/prescriptions/medication/{id:int}",
                (IMediator mediator, int id, UpdateMedicationPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Update prescription medication")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapDelete(
                "/prescriptions/medication/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(
                        new RemoveMedicationPrescription { PrescriptionMedicationId = id }
                    )
            )
            .AddNote("Remove prescription medication")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/prescriptions/medication/{id:int}/administer",
                (IMediator mediator, int id, PerformMedicationPrescription request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Administer prescription medication")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapDelete(
                "/prescriptions/medication/administration/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(
                        new RemoveMedicationPrescriptionAdministration { AdministrationId = id }
                    )
            )
            .AddNote("Remove prescription medication administration")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/recheck",
                (IMediator mediator, int id, AddRecheck request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Create recheck")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/recheck/{id:int}",
                (IMediator mediator, int id, UpdateRecheck request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Update recheck")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapDelete(
                "/recheck/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(new RemoveRecheck { PatientRecheckId = id })
            )
            .AddNote("Remove recheck")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/recheck/{id:int}/perform",
                (IMediator mediator, int id, PerformRecheck request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Perform recheck")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/note",
                async (IMediator mediator, HttpRequest httpReq) =>
                {
                    var form = await httpReq.ReadFormAsync();
                    _ = int.TryParse(form["patientId"], out int patientId);
                    _ = decimal.TryParse(form["weightValue"], out decimal weightValue);
                    _ = int.TryParse(form["weightUnit"], out int weightUnit);

                    var request = new AddPatientNote
                    {
                        PatientId = patientId,
                        WeightValue = string.IsNullOrWhiteSpace(form["weightValue"])
                            ? null
                            : weightValue,
                        WeightUnit = string.IsNullOrWhiteSpace(form["weightUnit"])
                            ? null
                            : (Api.Database.Entities.Hospital.Patients.Exams.WeightUnit)weightUnit,
                        Comments = string.IsNullOrWhiteSpace(form["comments"])
                            ? string.Empty
                            : form["comments"],
                        Files = form.Files,
                    };

                    return await mediator.Send(request);
                }
            )
            .AddNote("Vet or aux adds a note")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPut(
                "/note/{id:int}",
                (IMediator mediator, int id, UpdatePatientNote request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet or aux edits a note")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapDelete(
                "/note/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new RemovePatientNote { Id = id })
            )
            .AddNote("Vet or aux deletes a note")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapGet(
                "/{patientId:int}/notes/{noteId:int}/attachments/{attachmentId:int}",
                (IMediator mediator, int patientId, int noteId, int attachmentId) =>
                    mediator.Send(
                        new DownloadNoteAttachment
                        {
                            PatientId = patientId,
                            NoteId = noteId,
                            AttachmentId = attachmentId,
                        }
                    )
            )
            .AddNote("Vet or aux downloads note attachment")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/faecal-test",
                (IMediator mediator, int id, AddFaecalTest request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet adds a faecal test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/faecal-test/{id:int}",
                (IMediator mediator, int id, UpdateFaecalTest request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates a faecal test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapDelete(
                "/faecal-test/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new RemoveFaecalTest { Id = id })
            )
            .AddNote("Vet removes a faecal test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/blood-test",
                async (IMediator mediator, HttpRequest httpReq) =>
                {
                    var form = await httpReq.ReadFormAsync();
                    _ = int.TryParse(form["patientId"], out int patientId);

                    var request = new AddBloodTest
                    {
                        PatientId = patientId,
                        Comments = string.IsNullOrWhiteSpace(form["comments"])
                            ? string.Empty
                            : form["comments"],
                        Files = form.Files,
                    };

                    return await mediator.Send(request);
                }
            )
            .AddNote("Vet adds a blood test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/blood-test/{id:int}",
                (IMediator mediator, int id, UpdateBloodTest request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates a blood test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapDelete(
                "/blood-test/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new RemoveBloodTest { Id = id })
            )
            .AddNote("Vet removes a blood test")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapGet(
                "/{patientId:int}/blood-tests/{bloodTestId:int}/attachments/{attachmentId:int}",
                (IMediator mediator, int patientId, int bloodTestId, int attachmentId) =>
                    mediator.Send(
                        new DownloadBloodTestAttachment
                        {
                            PatientId = patientId,
                            BloodTestId = bloodTestId,
                            AttachmentId = attachmentId,
                        }
                    )
            )
            .AddNote("Vet or aux downloads blood tests attachment")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalPatient
            .MapPost(
                "/{id:int}/move",
                (IMediator mediator, int id, MovePatient request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet moves patient")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapPut(
                "/{id:int}/basic-details",
                (IMediator mediator, int id, UpdatePatientBasicDetails request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates patient basic details")
            .RequireAuthorization(vetPolicy);

        apiHospitalPatient
            .MapGet(
                "/search",
                (IMediator mediator, string query) =>
                    mediator.Send(new SearchPatients { Search = query })
            )
            .AddNote("Search for a patient")
            .RequireAuthorization(signedInPolicy);

        apiHospitalPatient
            .MapGet(
                "/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new ViewPatient { Id = id })
            )
            .AddNote("View patient details")
            .RequireAuthorization(signedInPolicy);

        apiHospitalPatient
            .MapGet("/status", (IMediator mediator) => mediator.Send(new ViewPatientCounts()))
            .AddNote("View patient counts by status")
            .RequireAuthorization(signedInPolicy);

        apiHospitalPatient
            .MapGet(
                "/status/{status:int}",
                (
                    IMediator mediator,
                    int status,
                    string search,
                    int page,
                    int pageSize,
                    int sortBy
                ) =>
                    mediator.Send(
                        new ViewPatients
                        {
                            Status = (PatientStatus)status,
                            Search = search,
                            Page = page,
                            PageSize = pageSize,
                            SortBy = (SortPatientsBy)sortBy,
                        }
                    )
            )
            .AddNote("Filter patients by status")
            .RequireAuthorization(signedInPolicy);

        var apiHospitalHomeCare = apiHospital.MapGroup("/home-care");

        apiHospitalHomeCare
            .MapPost(
                "/{id:int}/accept",
                (IMediator mediator, int id, AcceptHomeCare request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Orphan feeder accepts home care request")
            .RequireAuthorization(orphanFeederPolicy);

        apiHospitalHomeCare
            .MapPost(
                "/{id:int}/drop-off",
                (IMediator mediator, int id, DroppedOffHomeCare request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet accepts patient back as an inpatient")
            .RequireAuthorization(vetPolicy);

        apiHospitalHomeCare
            .MapPost(
                "/{id:int}/transfer",
                (IMediator mediator, int id, TransferHomeCare request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet transfers home carer")
            .RequireAuthorization(vetPolicy);

        apiHospitalHomeCare
            .MapGet("/home-carers", (IMediator mediator) => mediator.Send(new GetHomeCarers { }))
            .AddNote("Vet views home carer")
            .RequireAuthorization(vetPolicy);

        apiHospitalHomeCare
            .MapGet(
                "/{id:int}/messages",
                (IMediator mediator, int id) =>
                    mediator.Send(new ViewHomeCareMessages { HomeCareRequestId = id })
            )
            .AddNote("Orphan feeder views home care messages")
            .RequireAuthorization(orphanFeederPolicy);

        apiHospitalHomeCare
            .MapPost(
                "/{id:int}/message",
                async (IMediator mediator, HttpRequest httpReq) =>
                {
                    var form = await httpReq.ReadFormAsync();
                    _ = int.TryParse(form["homeCareRequestId"], out int homeCareRequestId);
                    _ = decimal.TryParse(form["weightValue"], out decimal weightValue);
                    _ = int.TryParse(form["weightUnit"], out int weightUnit);

                    var request = new AddHomeCareMessage
                    {
                        HomeCareRequestId = homeCareRequestId,
                        WeightValue = string.IsNullOrWhiteSpace(form["weightValue"])
                            ? null
                            : weightValue,
                        WeightUnit = string.IsNullOrWhiteSpace(form["weightUnit"])
                            ? null
                            : (Api.Database.Entities.Hospital.Patients.Exams.WeightUnit)weightUnit,
                        Message = string.IsNullOrWhiteSpace(form["message"])
                            ? string.Empty
                            : form["message"],
                        Files = form.Files,
                    };

                    return await mediator.Send(request);
                }
            )
            .AddNote("Vet or orphan feeder sends home care message")
            .RequireAuthorization(vetOrOrphanFeederPolicy);

        apiHospitalHomeCare
            .MapGet(
                "/message/{messageId:int}/attachments/{attachmentId:int}",
                (IMediator mediator, int messageId, int attachmentId) =>
                    mediator.Send(
                        new DownloadHomeCareMessageAttachment
                        {
                            MessageId = messageId,
                            AttachmentId = attachmentId,
                        }
                    )
            )
            .AddNote("Vet or orphan feeder downloads message attachment")
            .RequireAuthorization(vetOrOrphanFeederPolicy);

        apiHospitalHomeCare
            .MapGet(
                "/outstanding",
                (IMediator mediator) => mediator.Send(new ViewOutstandingHomeCareRequests())
            )
            .AddNote("Orphan feeder views outstanding home care requests")
            .RequireAuthorization(orphanFeederPolicy);

        apiHospitalHomeCare
            .MapGet(
                "/active",
                (IMediator mediator) => mediator.Send(new ViewMyActiveHomeCareRequests())
            )
            .AddNote("Orphan feeder views active home care requests")
            .RequireAuthorization(orphanFeederPolicy);

        var apiHospitalHusbandry = apiHospital.MapGroup("/husbandry");

        apiHospitalHusbandry
            .MapGet("/foods", (IMediator mediator) => mediator.Send(new GetFoods()))
            .AddNote("View foods")
            .RequireAuthorization(signedInPolicy);

        apiHospitalHusbandry
            .MapGet("/tags", (IMediator mediator) => mediator.Send(new GetTags()))
            .AddNote("View tags")
            .RequireAuthorization(signedInPolicy);

        apiHospitalHusbandry
            .MapGet("/quarantine-reasons", (IMediator mediator) => mediator.Send(new GetQuarantineReasons()))
            .AddNote("View quarantine reasons")
            .RequireAuthorization(signedInPolicy);

        apiHospitalHusbandry
            .MapPut("/food", (IMediator mediator, UpsertFood request) => mediator.Send(request))
            .AddNote("Update or create food")
            .RequireAuthorization(vetPolicy);

        apiHospitalHusbandry
            .MapPut("/tag", (IMediator mediator, UpsertTag request) => mediator.Send(request))
            .AddNote("Update or create tag")
            .RequireAuthorization(vetPolicy);

        apiHospitalHusbandry
            .MapPut("/quarantine-reason", (IMediator mediator, UpsertQuarantineReason request) => mediator.Send(request))
            .AddNote("Update or create quarantine reason")
            .RequireAuthorization(vetPolicy);

        var apiHospitalLocations = apiHospital.MapGroup("/locations");

        apiHospitalLocations
            .MapGet("/", (IMediator mediator) => mediator.Send(new GetAreas()))
            .AddNote("Get list of areas, including pens")
            .RequireAuthorization(signedInPolicy);

        apiHospitalLocations
            .MapPost("/area", (IMediator mediator, CreateArea request) => mediator.Send(request))
            .AddNote("Admin creates a new area")
            .RequireAuthorization(vetPolicy);

        apiHospitalLocations
            .MapPost("/pen", (IMediator mediator, CreatePen request) => mediator.Send(request))
            .AddNote("Admin creates a new pen")
            .RequireAuthorization(vetPolicy);

        apiHospitalLocations
            .MapPut(
                "/area/{id:int}",
                (IMediator mediator, int id, SetAreaEnabled request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Admin marks an area as enabled or disabled")
            .RequireAuthorization(vetPolicy);

        apiHospitalLocations
            .MapPut(
                "/pen/{id:int}",
                (IMediator mediator, int id, SetPenEnabled request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Admin marks a pen as enabled or disabled")
            .RequireAuthorization(vetPolicy);

        apiHospitalLocations
            .MapPost(
                "/pen/{id:int}/set-clean-status",
                (IMediator mediator, int id, SetPenCleanStatus request) => mediator.Send(request.WithId(id))
            )
            .AddNote("Husbandry marks a pen as being clean")
            .RequireAuthorization(signedInPolicy);

        apiHospitalLocations
            .MapPut(
                "/pen/{id:int}/area/{areaId:int}",
                (IMediator mediator, int id, int areaId) =>
                    mediator.Send(new MovePen { Id = id, AreaId = areaId })
            )
            .AddNote("Admin moves a pen to another area")
            .RequireAuthorization(vetPolicy);

        var apiHospitalMedications = apiHospital.MapGroup("/medications");

        apiHospitalMedications
            .MapGet("/", (IMediator mediator) => mediator.Send(new GetMedications()))
            .AddNote("View list of medications")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalMedications
            .MapPost("/", (IMediator mediator, ManageMedication request) => mediator.Send(request))
            .AddNote("Manage medication")
            .RequireAuthorization(vetPolicy);

        apiHospitalMedications
            .MapPost(
                "/concentration",
                (IMediator mediator, ManageMedicationConcentration request) =>
                    mediator.Send(request)
            )
            .AddNote("Manage medication concentration")
            .RequireAuthorization(vetPolicy);

        apiHospitalMedications
            .MapPost(
                "/species-dose",
                (IMediator mediator, ManageMedicationConcentrationSpeciesDose request) =>
                    mediator.Send(request)
            )
            .AddNote("Manage medication concentration species dose")
            .RequireAuthorization(vetPolicy);

        apiHospitalMedications
            .MapGet(
                "/administration-methods",
                (IMediator mediator) => mediator.Send(new GetAdministrationMethods())
            )
            .AddNote("View list of administration methods")
            .RequireAuthorization(vetOrAuxPolicy);

        var apiHospitalSpecies = apiHospital.MapGroup("/species");

        apiHospitalSpecies
            .MapGet("/", (IMediator mediator) => mediator.Send(new GetSpecies()))
            .AddNote("View list of species")
            .RequireAuthorization(signedInPolicy);

        apiHospitalSpecies
            .MapPut("/", (IMediator mediator, UpsertSpecies request) => mediator.Send(request))
            .AddNote("Update or create species")
            .RequireAuthorization(vetPolicy);

        apiHospitalSpecies
            .MapPut(
                "/variant",
                (IMediator mediator, UpsertSpeciesVariant request) => mediator.Send(request)
            )
            .AddNote("Update or create species variant")
            .RequireAuthorization(vetPolicy);

        var apiHospitalDailyTasks = apiHospital.MapGroup("/daily-tasks");

        apiHospitalDailyTasks
            .MapGet(
                "/",
                (IMediator mediator, string on) =>
                    mediator.Send(new ViewDailyTasks { Date = DateOnly.Parse(on) })
            )
            .AddNote("View list of rechecks and prescriptions, grouped by area, pen, and patient")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalDailyTasks
            .MapPost(
                "/custom-tasks/{id:int}/done",
                (IMediator mediator, int id) => mediator.Send(new MarkCustomTaskDone { Id = id })
            )
            .AddNote("Vet or aux marks a custom task as done")
            .RequireAuthorization(vetOrAuxPolicy);

        apiHospitalDailyTasks
            .MapPost(
                "/concerns/{id:int}/dismiss",
                (IMediator mediator, int id) => mediator.Send(new DismissConcern { Id = id })
            )
            .AddNote("Vet dismisses a husbandry concern")
            .RequireAuthorization(vetPolicy);

        apiHospitalDailyTasks
            .MapPost(
                "/report-concern",
                (IMediator mediator, ReportConcern request) => mediator.Send(request)
            )
            .AddNote("Husbandry reports a concern to the vets")
            .RequireAuthorization(signedInPolicy);

        apiHospitalDailyTasks
            .MapGet(
                "/concern-reasons",
                (IMediator mediator) => mediator.Send(new GetConcernReasons())
            )
            .AddNote("Husbandry views list of concern reasons")
            .RequireAuthorization(signedInPolicy);

        apiHospitalDailyTasks
            .MapPut(
                "/concern-category",
                (IMediator mediator, UpsertConcernCategory request) => mediator.Send(request)
            )
            .AddNote("Vet updates husbandry concern category")
            .RequireAuthorization(vetPolicy);

        apiHospitalDailyTasks
            .MapPut(
                "/concern-reason",
                (IMediator mediator, UpsertConcernReason request) => mediator.Send(request)
            )
            .AddNote("Vet updates husbandry concern reason")
            .RequireAuthorization(vetPolicy);

        apiHospitalDailyTasks
            .MapGet(
                "/custom-tasks",
                (IMediator mediator) => mediator.Send(new GetCustomDailyTasks())
            )
            .AddNote("Vet views list of custom tasks")
            .RequireAuthorization(vetPolicy);

        apiHospitalDailyTasks
            .MapPost(
                "/custom-task",
                (IMediator mediator, UpsertCustomDailyTask request) => mediator.Send(request)
            )
            .AddNote("Vet creates a custom task")
            .RequireAuthorization(vetPolicy);

        apiHospitalDailyTasks
            .MapPut(
                "/custom-task/{id:int}",
                (IMediator mediator, int id, UpsertCustomDailyTask request) => mediator.Send(request.WithId(id))
            )
            .AddNote("Vet updates a custom task")
            .RequireAuthorization(vetPolicy);

        var apiHospitalBoards = apiHospital.MapGroup("/boards");

        apiHospitalBoards
            .MapGet("/", (IMediator mediator) => mediator.Send(new GetBoards()))
            .AddNote("View list of patient boards")
            .RequireAuthorization(signedInPolicy);

        apiHospitalBoards
            .MapGet(
                "/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new GetBoard { Id = id })
            )
            .AddNote("View a specific board")
            .RequireAuthorization(signedInPolicy);

        apiHospitalBoards
            .MapGet(
                "/today-admissions",
                (IMediator mediator) => mediator.Send(new GetTodayAdmissions())
            )
            .AddNote("View today's admissions")
            .RequireAuthorization(signedInPolicy);

        apiHospitalBoards
            .MapPost("/", (IMediator mediator, UpsertBoard request) => mediator.Send(request))
            .AddNote("Vet or admin manages a board")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapGet(
                "/messages",
                (IMediator mediator) => mediator.Send(new GetBoardMessages())
            )
            .AddNote("View all board messages")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapPost(
                "/message",
                (IMediator mediator, AddBoardMessage request) => mediator.Send(request)
            )
            .AddNote("Vet adds a message to appear on all boards")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapPost(
                "/{id:int}/message",
                (IMediator mediator, int id, AddBoardMessage request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Vet adds a message to appear on a board")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapDelete(
                "/message/{id:int}",
                (IMediator mediator, int id) =>
                    mediator.Send(new ExpireBoardMessage { BoardId = id })
            )
            .AddNote("Vet expires a board message")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapGet(
                "/custom-pens",
                (IMediator mediator) => mediator.Send(new GetBoardCustomPens())
            )
            .AddNote("View all board custom pens")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapPut(
                "/custom-pen",
                (IMediator mediator, UpsertBoardCustomPen request) => mediator.Send(request)
            )
            .AddNote("Vet adds a custom pen to appear on a board")
            .RequireAuthorization(vetPolicy);

        apiHospitalBoards
            .MapPost(
                "/complete-task",
                (IMediator mediator, MarkBoardTaskComplete request) => mediator.Send(request)
            )
            .AddNote("User marks a task on a board as completed")
            .RequireAuthorization(signedInPolicy);

        apiHospital
            .MapGet("/summary", (IMediator mediator) => mediator.Send(new GetPatientSummary()))
            .AddNote("Volunteer views summary list of patients")
            .RequireAuthorization(signedInPolicy);
    }

    private static void RegisterAccountRoutes(RouteGroupBuilder api)
    {
        var apiAccount = api.MapGroup("/account");

        apiAccount
            .MapPost("/login", (IMediator mediator, Login request) => mediator.Send(request))
            .AddNote("Unauthenticated user sends their username and password to login")
            .RequireRateLimiting(loginRateLimiterPolicy);

        apiAccount
            .MapPost(
                "/password/reset",
                (IMediator mediator, RequestPasswordReset request) => mediator.Send(request)
            )
            .AddNote(
                "Unauthenticated user requests email to be sent to them for resetting their password"
            )
            .RequireRateLimiting(loginRateLimiterPolicy);

        apiAccount
            .MapPut(
                "/password/reset",
                (IMediator mediator, ResetPassword request) => mediator.Send(request)
            )
            .AddNote("Unauthenticated user uses emailed token to reset their password")
            .RequireRateLimiting(loginRateLimiterPolicy);

        apiAccount
            .MapGet("/users", (IMediator mediator) => mediator.Send(new GetAccounts()))
            .AddNote("Admin views all users' account info")
            .RequireAuthorization(adminPolicy);

        apiAccount
            .MapPost(
                "/beacon-sync",
                (IMediator mediator, BeaconSync request) => mediator.Send(request)
            )
            .AddNote("Admin synchronises accounts with Beacon CRM")
            .RequireAuthorization(adminPolicy);

        apiAccount
            .MapPost(
                "/send-invitations",
                (IMediator mediator, SendInvitations request) => mediator.Send(request)
            )
            .AddNote("Admin rolls out the application to a team or individual user")
            .RequireAuthorization(adminPolicy);

        apiAccount
            .MapPost(
                "/users",
                (IMediator mediator, CreateAccount request) => mediator.Send(request)
            )
            .AddNote("Admin creates an account")
            .RequireAuthorization(adminPolicy);

        apiAccount
            .MapGet("/users/me", (IMediator mediator) => mediator.Send(new GetAccountInfo()))
            .AddNote("Authenticated user accesses their account info")
            .RequireAuthorization(signedInPolicy);

        apiAccount
            .MapPut(
                "/users/me",
                (IMediator mediator, UpdateAccountInfo request) => mediator.Send(request)
            )
            .AddNote("Authenticated user updates their account info")
            .RequireAuthorization(signedInPolicy);

        apiAccount
            .MapPost(
                "/users/me/subscribe",
                (IMediator mediator, Subscribe request) => mediator.Send(request)
            )
            .AddNote("Authenticated user subscribes to push notifications")
            .RequireAuthorization(signedInPolicy);

        apiAccount
            .MapGet(
                "/users/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new GetAccountInfo { Id = id })
            )
            .AddNote("Admin accesses account info of another user")
            .RequireAuthorization(adminPolicy);

        apiAccount
            .MapPut(
                "/users/{id:int}",
                (IMediator mediator, int id, UpdateAccount request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Admin updates the account info of another user")
            .RequireAuthorization(adminPolicy);
    }

    private static void RegisterRotaRoutes(RouteGroupBuilder api)
    {
        var apiRota = api.MapGroup("/rota");

        apiRota
            .MapGet("/jobs", (IMediator mediator) => mediator.Send(new GetJobs()))
            .AddNote("Authenticated user views list of jobs")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPut("/jobs", (IMediator mediator, UpdateJobs request) => mediator.Send(request))
            .AddNote("Admin updates list of jobs")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/missing-reasons",
                (IMediator mediator) => mediator.Send(new GetMissingReasons())
            )
            .AddNote("Authenticated user views list of missing reasons")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPut(
                "/missing-reasons",
                (IMediator mediator, UpdateMissingReasons request) => mediator.Send(request)
            )
            .AddNote("Admin updates list of missing reasons")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet("/times", (IMediator mediator) => mediator.Send(new GetTimes()))
            .AddNote("Authenticated user views list of times")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPut("/times", (IMediator mediator, UpdateTimes request) => mediator.Send(request))
            .AddNote("Admin updates list of times")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet("/requirements", (IMediator mediator) => mediator.Send(new GetRequirements()))
            .AddNote("Admin views list of shift requirements")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPut(
                "/requirements",
                (IMediator mediator, UpdateRequirements request) => mediator.Send(request)
            )
            .AddNote("Admin updates list of requirements")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/assignable-areas",
                (IMediator mediator) => mediator.Send(new GetAssignableAreas())
            )
            .AddNote("Authenticated user views list of assignable areas")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPut(
                "/assignable-areas",
                (IMediator mediator, UpdateAssignableAreas request) => mediator.Send(request)
            )
            .AddNote("Admin updates list of assignable areas")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/assignable-shifts",
                (IMediator mediator) => mediator.Send(new GetAssignableShifts())
            )
            .AddNote("Admin views list of assignable shifts")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPut(
                "/assignable-shifts",
                (IMediator mediator, UpdateAssignableShifts request) => mediator.Send(request)
            )
            .AddNote("Admin updates list of assignable shifts")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPut(
                "/assign-area",
                (IMediator mediator, AssignArea request) => mediator.Send(request)
            )
            .AddNote("Admin assigns an area for an attendance")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/users/me/regular-shifts",
                (IMediator mediator) => mediator.Send(new GetRegularShifts())
            )
            .AddNote("Authenticated user views their regular shifts")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapGet(
                "/users/{id:int}/regular-shifts",
                (IMediator mediator, int id) => mediator.Send(new GetRegularShifts { UserId = id })
            )
            .AddNote("Admin views regular shifts of user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPost(
                "/users/{id:int}/regular-shifts",
                (IMediator mediator, int id, AddRegularShift request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Admin adds regular shift for user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapDelete(
                "/users/{id:int}/regular-shift/{shiftId:int}",
                (IMediator mediator, int id, int shiftId) =>
                    mediator.Send(new DeleteRegularShift { UserId = id, ShiftId = shiftId })
            )
            .AddNote("Admin removes regular shift for user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet("/shifts", (IMediator mediator) => mediator.Send(new GetUserRota()))
            .AddNote("Authenticated user views their rota")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPost(
                "/shifts/confirm",
                (IMediator mediator, ConfirmShift request) => mediator.Send(request)
            )
            .AddNote("Authenticated user confirms a shift")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapPost(
                "/shifts/deny",
                (IMediator mediator, DenyShift request) => mediator.Send(request)
            )
            .AddNote("Authenticated user denies a shift")
            .RequireAuthorization(signedInPolicy);

        apiRota
            .MapGet(
                "/shifts/{start:datetime}/{end:datetime}",
                (IMediator mediator, DateOnly start, DateOnly end) =>
                    mediator.Send(new ViewRota { Start = start, End = end })
            )
            .AddNote("Admin views the rota")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/user/{id:int}/shifts",
                (IMediator mediator, int id) => mediator.Send(new GetUserRota { UserId = id })
            )
            .AddNote("Admin views rota for user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPost(
                "/user/{id:int}/shifts/confirm",
                (IMediator mediator, int id, ConfirmShift request) =>
                    mediator.Send(request.WithId(id))
            )
            .AddNote("Admin confirms a shift for user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPost(
                "/user/{id:int}/shifts/deny",
                (IMediator mediator, int id, DenyShift request) => mediator.Send(request.WithId(id))
            )
            .AddNote("Admin denies a shift for user")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPost(
                "/add-newbie",
                (IMediator mediator, AddNewbie request) => mediator.Send(request)
            )
            .AddNote("Admin adds a newbie to a shift")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapDelete(
                "/newbie/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new RemoveNewbie { Id = id })
            )
            .AddNote("Admin removes a newbie from a shift")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapPost(
                "/work-experience",
                (IMediator mediator, AddWorkExperience request) => mediator.Send(request)
            )
            .AddNote("Admin adds a work experience volunteer")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapDelete(
                "/work-experience/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new RemoveWorkExperience { Id = id })
            )
            .AddNote("Admin removes a work experience volunteer")
            .RequireAuthorization(adminPolicy);

        apiRota
            .MapGet(
                "/reports/{start:datetime}/{end:datetime}",
                (IMediator mediator, DateOnly start, DateOnly end) =>
                    mediator.Send(new ViewAttendance { Start = start, End = end })
            )
            .AddNote("Admin views the attendance report")
            .RequireAuthorization(adminPolicy);
    }

    private static void RegisterNotifyRoutes(RouteGroupBuilder api)
    {
        var apiNotify = api.MapGroup("/notify");
        apiNotify
            .MapPost(
                "/not-confirmed-next-shift",
                (IMediator mediator) => mediator.Send(new NotConfirmedNextShift())
            )
            .AddNote("Send notification if not confirmed next shift");

        apiNotify
            .MapPost("/urgent-shifts", (IMediator mediator) => mediator.Send(new UrgentShifts()))
            .AddNote("Send notification for urgent shifts");

        apiNotify
            .MapPost(
                "/notices",
                (IMediator mediator) => mediator.Send(new SendNoticeNotifications())
            )
            .AddNote("Send notifications for notices");
    }

    private static void RegisterClockingRoutes(RouteGroupBuilder api)
    {
        var apiClocking = api.MapGroup("/clocking");
        apiClocking
            .MapPost("/in", (IMediator mediator, ClockIn request) => mediator.Send(request))
            .AddNote("Clock volunteer in")
            .RequireAuthorization(clockingPolicy);

        apiClocking
            .MapPost("/out", (IMediator mediator, ClockOut request) => mediator.Send(request))
            .AddNote("Clock volunteer out")
            .RequireAuthorization(clockingPolicy);

        apiClocking
            .MapPost(
                "/visitor/in",
                (IMediator mediator, VisitorClockIn request) => mediator.Send(request)
            )
            .AddNote("Clock visitor in")
            .RequireAuthorization(clockingPolicy);

        apiClocking
            .MapPost(
                "/visitor/out",
                (IMediator mediator, VisitorClockOut request) => mediator.Send(request)
            )
            .AddNote("Clock visitor out")
            .RequireAuthorization(clockingPolicy);

        apiClocking
            .MapGet(
                "/view",
                (IMediator mediator, string? date) => mediator.Send(new GetClockingRota(date))
            )
            .AddNote("View clocking rota")
            .RequireAuthorization(clockingPolicy);
    }

    private static void RegisterNoticeRoutes(RouteGroupBuilder api)
    {
        var apiNotices = api.MapGroup("/notices");
        apiNotices
            .MapPost(
                "/",
                async (IMediator mediator, HttpRequest httpReq) =>
                {
                    var form = await httpReq.ReadFormAsync();
                    _ = int.TryParse(form["roles"], out int roles);
                    var sendAtString = form["sendAt"].ToString();
                    var questionsString = form["questions"].ToString();
                    DateTime? sendAt = string.IsNullOrWhiteSpace(sendAtString)
                        ? null
                        : DateTime.Parse(
                            sendAtString,
                            null,
                            System.Globalization.DateTimeStyles.AdjustToUniversal |
                            System.Globalization.DateTimeStyles.AssumeUniversal
                          );

                    var request = new CreateNotice
                    {
                        Title = form["title"],
                        Content = form["content"],
                        SendAt = sendAt == DateTime.MinValue ? null : sendAt,
                        Roles = (Api.Database.Entities.Account.AccountRoles)roles,
                        Files = form.Files,
                        Questions = JsonConvert.DeserializeObject<List<CreateNotice.CreateNoticeQuestion>>(questionsString)
                    };

                    return await mediator.Send(request);
                }
            )
            .AddNote("Admin creates a new notice")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapPut(
                "/{id:int}",
                async (IMediator mediator, int id, HttpRequest httpReq) =>
                {
                    var form = await httpReq.ReadFormAsync();
                    _ = int.TryParse(form["roles"], out int roles);
                    var sendAtString = form["sendAt"].ToString();
                    DateTime? sendAt = string.IsNullOrWhiteSpace(sendAtString)
                        ? null
                        : DateTime.Parse(
                            sendAtString,
                            null,
                            System.Globalization.DateTimeStyles.AdjustToUniversal |
                            System.Globalization.DateTimeStyles.AssumeUniversal
                          );

                    var request = new UpdateNotice
                    {
                        Id = id,
                        Title = form["title"],
                        Content = form["content"],
                        SendAt = sendAt == DateTime.MinValue ? null : sendAt,
                        Roles = (Api.Database.Entities.Account.AccountRoles)roles,
                        Files = form.Files,
                    };

                    return await mediator.Send(request);
                }
            )
            .AddNote("Admin updates an existing notice")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapGet(
                "/{noticeId:int}/files/{attachmentId:int}",
                (IMediator mediator, int noticeId, int attachmentId) =>
                    mediator.Send(
                        new DownloadNoticeAttachment
                        {
                            NoticeId = noticeId,
                            AttachmentId = attachmentId,
                        }
                    )
            )
            .AddNote("User downloads notice attachment")
            .RequireAuthorization(signedInPolicy);

        apiNotices
            .MapGet("/", (IMediator mediator) => mediator.Send(new ListNotices()))
            .AddNote("User views list of notices")
            .RequireAuthorization(signedInPolicy);

        apiNotices
            .MapGet(
                "/summary",
                (IMediator mediator) => mediator.Send(new ViewNoticeInteractionSummary { })
            )
            .AddNote("Admin views interaction summary")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapGet(
                "/{id:int}/interactions",
                (IMediator mediator, int id) =>
                    mediator.Send(new ViewNoticeInteractions { NoticeId = id })
            )
            .AddNote("Admin views notice interactions")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapGet(
                "/{id:int}/question-responses",
                (IMediator mediator, int id) =>
                    mediator.Send(new ViewNoticeQuestionResponses { NoticeId = id })
            )
            .AddNote("Admin views notice question responses")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapDelete(
                "/{id:int}",
                (IMediator mediator, int id) => mediator.Send(new DeleteNotice { NoticeId = id })
            )
            .AddNote("Admin deletes a notice")
            .RequireAuthorization(adminPolicy);

        apiNotices
            .MapPost(
                "/{id:int}/open",
                (IMediator mediator, int id) => mediator.Send(new OpenNotice { NoticeId = id })
            )
            .AddNote("User opens a notice, returns the content")
            .RequireAuthorization(signedInPolicy);

        apiNotices
            .MapPost(
                "/{id:int}/respond",
                (IMediator mediator, int id, RespondNoticeQuestions request) => mediator.Send(request)
            )
            .AddNote("User submits response for notice questions")
            .RequireAuthorization(signedInPolicy);

        apiNotices
            .MapPost(
                "/{id:int}/close",
                (IMediator mediator, int id) => mediator.Send(new CloseNotice { NoticeId = id })
            )
            .AddNote("User closes a notice")
            .RequireAuthorization(signedInPolicy);
    }
}
