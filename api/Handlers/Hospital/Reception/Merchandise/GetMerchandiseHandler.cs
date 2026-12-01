using Api.Database;
using Api.Database.Entities.Hospital.Reception;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Handlers.Hospital.Reception.Merchandise;

public class GetMerchandise : IRequest<IResult>
{
}

public class GetMerchandiseHandler : IRequestHandler<GetMerchandise, IResult>
{
    private readonly IDatabaseRepository _repository;

    public GetMerchandiseHandler(IDatabaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IResult> Handle(GetMerchandise request, CancellationToken cancellationToken)
    {
        var categories = await _repository.GetAll<MerchandiseCategory>(x => true, tracking: false, x => x.Include(y => y.MerchandiseItems));
        return Results.Ok(categories.OrderBy(x => x.Name));
    }
}
