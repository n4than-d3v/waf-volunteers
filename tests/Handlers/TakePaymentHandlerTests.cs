
using System.Linq.Expressions;
using Api.Database;
using Api.Database.Entities.Hospital.Reception;
using Api.Handlers.Hospital.Reception;
using Api.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Xunit;

using static Api.Services.BeaconService;

namespace Api.Tests.Handlers.Hospital.Reception;

public class TakePaymentHandlerTests
{
    private readonly Mock<IDatabaseRepository> _repository = new();
    private readonly Mock<IBeaconService> _beaconService = new();

    private readonly List<TakePaymentCommand> _commands = [];

    public TakePaymentHandlerTests()
    {
        _repository
            .Setup(x => x.GetAll<MerchandiseItem>(
                It.IsAny<Expression<Func<MerchandiseItem, bool>>>(),
                false, null))
            .ReturnsAsync(new List<MerchandiseItem>
            {
                new()
                {
                    Id = 1,
                    WooCommerceProductId = 1001,
                    Name = "Honey",
                    Price = 10.00m
                },
                new()
                {
                    Id = 2,
                    WooCommerceProductId = 1002,
                    Name = "Jam",
                    Price = 5.00m
                },
                new()
                {
                    Id = 3,
                    WooCommerceProductId = 1003,
                    Name = "Chutney",
                    Price = 7.50m
                }
            });

        _beaconService
            .Setup(x => x.TakePayment(It.IsAny<TakePaymentCommand>()))
            .Callback<TakePaymentCommand>(command =>
                _commands.Add(command))
            .Returns(Task.FromResult(true));
    }

    private TakePaymentHandler CreateHandler()
    {
        return new TakePaymentHandler(
            _repository.Object,
            _beaconService.Object);
    }

    private static TakePayment CreateRequest(
        List<TakePayment.Purchase>? merchandise = null,
        List<TakePayment.Payment>? payments = null)
    {
        return new TakePayment
        {
            PersonId = 123,
            Merchandise = merchandise ?? [],
            Payments = payments ?? []
        };
    }

    private static TakePayment.Purchase Purchase(
        int id,
        int quantity = 1)
    {
        return new TakePayment.Purchase
        {
            Id = id,
            Quantity = quantity
        };
    }

    private static TakePayment.Payment Payment(
        string method,
        decimal value,
        string? receipt = null)
    {
        return new TakePayment.Payment
        {
            PaymentMethod = method,
            Value = value,
            ReceiptNumber = receipt
        };
    }

    private static decimal MerchandiseAmount(TakePaymentCommand command)
        => command.c_merchandise_amount.value;

    private static decimal DonationAmount(TakePaymentCommand command)
        => command.c_donation_amount.value;

    private async Task Execute(TakePayment request)
    {
        var result = await CreateHandler().Handle(
            request,
            CancellationToken.None);

        result.Should().BeOfType<Ok>();
    }

    private void VerifyCallCount(int expected)
    {
        _commands.Should().HaveCount(expected);

        _beaconService.Verify(
            x => x.TakePayment(It.IsAny<TakePaymentCommand>()),
            Times.Exactly(expected));
    }

    // --------------------------------------------------
    // NO MERCHANDISE
    // --------------------------------------------------

    [Fact]
    public async Task NoMerchandise_AllPaymentsAreDonations()
    {
        var request = CreateRequest(
            payments:
            [
                Payment("Card", 10m, "12345"),
                Payment("Cash", 5m)
            ]);

        await Execute(request);

        VerifyCallCount(2);

        MerchandiseAmount(_commands[0]).Should().Be(0m);
        DonationAmount(_commands[0]).Should().Be(10m);

        MerchandiseAmount(_commands[1]).Should().Be(0m);
        DonationAmount(_commands[1]).Should().Be(5m);

        _commands.Should().OnlyContain(x =>
            string.IsNullOrEmpty(
                x.c_merchandise_list_items_or_supplement_purchased));
    }

    // --------------------------------------------------
    // MERCHANDISE ONLY
    // --------------------------------------------------

    [Fact]
    public async Task MerchandisePaidExactly_AllPaymentIsMerchandise()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [Payment("Card", 10m, "12345")]);

        await Execute(request);

        VerifyCallCount(1);

        MerchandiseAmount(_commands[0]).Should().Be(10m);
        DonationAmount(_commands[0]).Should().Be(0m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");
    }

    [Fact]
    public async Task MerchandiseUnderpaid_NoDonationRecorded()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [Payment("Card", 7m, "12345")]);

        await Execute(request);

        VerifyCallCount(1);

        MerchandiseAmount(_commands[0]).Should().Be(7m);
        DonationAmount(_commands[0]).Should().Be(0m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");
    }

    // --------------------------------------------------
    // MERCHANDISE AND DONATION IN SAME PAYMENT
    // --------------------------------------------------

    [Fact]
    public async Task SinglePayment_ExceedsMerchandise_SplitsAmountsInSameCommand()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [Payment("Card", 15m, "12345")]);

        await Execute(request);

        VerifyCallCount(1);

        MerchandiseAmount(_commands[0]).Should().Be(10m);
        DonationAmount(_commands[0]).Should().Be(5m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");
    }

    // --------------------------------------------------
    // MULTIPLE PAYMENTS
    // --------------------------------------------------

    [Fact]
    public async Task MultiplePayments_SplitMerchandiseAcrossPayments()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [
                Payment("Card", 7m, "12345"),
                Payment("Cash", 7m)
            ]);

        await Execute(request);

        VerifyCallCount(2);

        // First payment: £7 merchandise
        MerchandiseAmount(_commands[0]).Should().Be(7m);
        DonationAmount(_commands[0]).Should().Be(0m);

        // Second payment: £3 merchandise + £4 donation
        MerchandiseAmount(_commands[1]).Should().Be(3m);
        DonationAmount(_commands[1]).Should().Be(4m);

        // Merchandise description must only be included once
        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");

        _commands[1]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().BeEmpty();
    }

    [Fact]
    public async Task FirstPaymentExceedsMerchandise_SecondPaymentIsDonation()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [
                Payment("Card", 15m, "12345"),
                Payment("Cash", 5m)
            ]);

        await Execute(request);

        VerifyCallCount(2);

        MerchandiseAmount(_commands[0]).Should().Be(10m);
        DonationAmount(_commands[0]).Should().Be(5m);

        MerchandiseAmount(_commands[1]).Should().Be(0m);
        DonationAmount(_commands[1]).Should().Be(5m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");

        _commands[1]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().BeEmpty();
    }

    [Fact]
    public async Task MultiplePayments_MerchandisePaidAcrossSeveralPayments()
    {
        var request = CreateRequest(
            [Purchase(1)],
            [
                Payment("Cash", 2m),
                Payment("Card", 3m, "12345"),
                Payment("Cash", 5m),
                Payment("Card", 4m, "67890")
            ]);

        await Execute(request);

        VerifyCallCount(4);

        MerchandiseAmount(_commands[0]).Should().Be(2m);
        MerchandiseAmount(_commands[1]).Should().Be(3m);
        MerchandiseAmount(_commands[2]).Should().Be(5m);
        MerchandiseAmount(_commands[3]).Should().Be(0m);

        DonationAmount(_commands[0]).Should().Be(0m);
        DonationAmount(_commands[1]).Should().Be(0m);
        DonationAmount(_commands[2]).Should().Be(0m);
        DonationAmount(_commands[3]).Should().Be(4m);

        // Only the first merchandise payment includes the description
        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1");

        _commands.Skip(1).Should().OnlyContain(x =>
            string.IsNullOrEmpty(
                x.c_merchandise_list_items_or_supplement_purchased));
    }

    // --------------------------------------------------
    // MULTIPLE MERCHANDISE ITEMS
    // --------------------------------------------------

    [Fact]
    public async Task MultipleMerchandiseItems_CalculatesCorrectTotal()
    {
        var request = CreateRequest(
            [
                Purchase(1, 2), // £20 honey
                Purchase(2, 1)  // £5 jam
            ],
            [
                Payment("Card", 15m, "12345"),
                Payment("Cash", 15m)
            ]);

        await Execute(request);

        VerifyCallCount(2);

        // Total merchandise = £25
        MerchandiseAmount(_commands[0]).Should().Be(15m);
        MerchandiseAmount(_commands[1]).Should().Be(10m);

        DonationAmount(_commands[0]).Should().Be(0m);
        DonationAmount(_commands[1]).Should().Be(5m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x2, 1002x1");

        _commands[1]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().BeEmpty();
    }

    [Fact]
    public async Task MultipleMerchandiseItems_AllDescriptionsIncludedOnce()
    {
        var request = CreateRequest(
            [
                Purchase(1, 1),
                Purchase(2, 2),
                Purchase(3, 1)
            ],
            [Payment("Card", 50m, "12345")]);

        await Execute(request);

        VerifyCallCount(1);

        MerchandiseAmount(_commands[0]).Should().Be(27.50m);
        DonationAmount(_commands[0]).Should().Be(22.50m);

        _commands[0]
            .c_merchandise_list_items_or_supplement_purchased
            .Should().Be("1001x1, 1002x2, 1003x1");
    }

    // --------------------------------------------------
    // PAYMENT METHODS AND RECEIPTS
    // --------------------------------------------------

    [Fact]
    public async Task CardPayment_IncludesReceiptNumber()
    {
        var request = CreateRequest(
            payments: [Payment("Card", 10m, "CARD123")]);

        await Execute(request);

        _commands[0].c_txn_number.Should().Be("CARD123");
    }

    [Fact]
    public async Task CashPayment_DoesNotIncludeReceiptNumber()
    {
        var request = CreateRequest(
            payments: [Payment("Cash", 10m, "CASH123")]);

        await Execute(request);

        _commands[0].c_txn_number.Should().BeEmpty();
    }

    // --------------------------------------------------
    // EMPTY REQUESTS
    // --------------------------------------------------

    [Fact]
    public async Task NoPayments_DoesNotCallBeacon()
    {
        var request = CreateRequest(
            [Purchase(1)],
            []);

        await Execute(request);

        VerifyCallCount(0);
    }

    [Fact]
    public async Task NoMerchandiseAndNoPayments_DoesNotCallBeacon()
    {
        var request = CreateRequest();

        await Execute(request);

        VerifyCallCount(0);
    }

    // --------------------------------------------------
    // VALIDATION
    // --------------------------------------------------

    [Fact]
    public async Task InvalidMerchandiseId_ReturnsBadRequest()
    {
        var request = CreateRequest(
            [Purchase(999)],
            [Payment("Card", 10m)]);

        var result = await CreateHandler().Handle(
            request,
            CancellationToken.None);

        result.Should().BeOfType<BadRequest<string>>();

        VerifyCallCount(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InvalidMerchandiseQuantity_ReturnsBadRequest(int quantity)
    {
        var request = CreateRequest(
            [Purchase(1, quantity)],
            [Payment("Card", 10m)]);

        var result = await CreateHandler().Handle(
            request,
            CancellationToken.None);

        result.Should().BeOfType<BadRequest<string>>();

        VerifyCallCount(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public async Task InvalidPaymentAmount_ReturnsBadRequest(decimal amount)
    {
        var request = CreateRequest(
            payments: [Payment("Card", amount)]);

        var result = await CreateHandler().Handle(
            request,
            CancellationToken.None);

        result.Should().BeOfType<BadRequest<string>>();

        VerifyCallCount(0);
    }
}
