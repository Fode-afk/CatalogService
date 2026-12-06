using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Errors;
using migApp.Shared.Domain.ValueObjects;
using migApp.Shared.Results;
using migApp.Shared.Validation;

namespace CatalogService.Application.Features.Commands.SetProductMarkets;

internal static class ProductMarketsSetDataBuilder
{
    public static Result<IReadOnlyCollection<Market>> Build(SetProductMarketsCommand request)
    {
        var v = new ValidationCollector();
        var markets = new List<Market>(request.Markets.Count);
        var seen = new HashSet<Market>();

        for (var i = 0; i < request.Markets.Count; i++)
        {
            var field = $"Markets[{i}]";

            var market = v.Validate(field, Market.Create(request.Markets[i]));
            if (market is null)
                continue;

            if (!seen.Add(market))
            {
                v.Add(field, ProductErrors.DuplicateMarket());
                continue;
            }

            markets.Add(market);
        }

        if (v.HasErrors)
            return v.ToError();

        return markets;
    }
}