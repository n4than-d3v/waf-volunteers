
using Api.Database;
using Api.Database.Entities.Hospital.Reception;
using Api.Services;
using MediatR;
using static Api.Services.BeaconService;

namespace Api.Handlers.Hospital.Reception;

public class TakePayment : IRequest<IResult>
{
    public bool HasVisitedBefore { get; set; }
    public int FirstTimePaymentId { get; set; }

    public int PersonId { get; set; }
    public List<Purchase> Merchandise { get; set; }
    public List<Payment> Payments { get; set; }

    public class Purchase
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
    }

    public class Payment
    {
        public string PaymentMethod { get; set; }
        public decimal Value { get; set; }
        public int? ReceiptNumber { get; set; }
    }
}

public class TakePaymentHandler : IRequestHandler<TakePayment, IResult>
{
    private readonly IDatabaseRepository _repository;
    private readonly IBeaconService _beaconService;

    public TakePaymentHandler(IDatabaseRepository repository, IBeaconService beaconService)
    {
        _beaconService = beaconService;
        _repository = repository;
    }

    public async Task<IResult> Handle(TakePayment request, CancellationToken cancellationToken)
    {
        bool success = false;

        var merchandise = await _repository.GetAll<MerchandiseItem>(
            x => true,
            tracking: false
        );

        var merchandiseLookup = merchandise.ToDictionary(x => x.Id);

        // Validate merchandise IDs
        if (request.Merchandise.Any(x => !merchandiseLookup.ContainsKey(x.Id)))
            return Results.BadRequest("Invalid merchandise item.");

        // Validate quantities
        if (request.Merchandise.Any(x => x.Quantity <= 0))
            return Results.BadRequest("Merchandise quantities must be greater than zero.");

        // Validate payments
        if (request.Payments.Any(x => x.Value <= 0))
            return Results.BadRequest("Payment amounts must be greater than zero.");

        // Calculate total merchandise cost
        var merchandiseTotal = request.Merchandise.Sum(purchase =>
            merchandiseLookup[purchase.Id].Price * purchase.Quantity
        );

        var remainingMerchandise = merchandiseTotal;
        var savedMerchandiseDescription = false;

        string GetMerchandiseDescription()
        {
            if (savedMerchandiseDescription)
                return string.Empty;

            var description = string.Join(", ", request.Merchandise.Select(purchase =>
                $"{merchandiseLookup[purchase.Id].WooCommerceProductId}x{purchase.Quantity}"
            ));

            savedMerchandiseDescription = true;

            return description;
        }

        for (int i = 0; i < request.Payments.Count; i++)
        {
            var payment = request.Payments[i];

            // Allocate payment between merchandise and donation
            var merchandiseAmount = Math.Min(payment.Value, remainingMerchandise);
            var donationAmount = payment.Value - merchandiseAmount;

            remainingMerchandise -= merchandiseAmount;

            var command = new TakePaymentCommand
            {
                c_person = [request.PersonId],
                c_payment_date = DateTime.UtcNow,
                c_payment_method = [payment.PaymentMethod],
                c_txn_number = payment.PaymentMethod == "Card"
                    ? $"{payment.ReceiptNumber}"
                    : string.Empty,

                c_merchandise_list_items_or_supplement_purchased = merchandiseAmount > 0
                    ? GetMerchandiseDescription()
                    : string.Empty,

                c_merchandise_amount = new TakePaymentCommand.Currency(merchandiseAmount),
                c_donation_amount = new TakePaymentCommand.Currency(donationAmount)
            };

            if (request.HasVisitedBefore || i != 0)
            {
                success = await _beaconService.TakePayment(command);
            }
            else
            {
                success = await _beaconService.TakeFirstTimePayment(request.FirstTimePaymentId, command);
            }
        }

        if (success) return Results.NoContent();
        return Results.BadRequest();
    }
}
