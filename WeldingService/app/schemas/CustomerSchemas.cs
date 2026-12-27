using System.ComponentModel.DataAnnotations;
using WeldingService.Models;

namespace WeldingService.Schemas;

public record CustomerCreate(
    [Required, MaxLength(120)] string Name,
    [Phone] string? Phone = null,
    [EmailAddress] string? Email = null,
    string? VkProfile = null)
{
    public Customer ToEntity() => new()
    {
        Name = Name.Trim(),
        Phone = Phone?.Trim(),
        Email = Email?.Trim(),
        VkProfile = VkProfile?.Trim()
    };
}

public record CustomerResponse(int Id, string Name)
{
    public static CustomerResponse From(Customer c) => new(c.Id, c.Name);
}