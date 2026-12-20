using System.ComponentModel.DataAnnotations;

namespace EGStartups_Application.Features.Products.Contracts;

public sealed record SetProductStatusRequest(
    [param: Required] bool? IsActive);
