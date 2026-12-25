using System.Text.Json.Serialization;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProductSortBy
{
    Price,
    Newest,
    Popularity
}
