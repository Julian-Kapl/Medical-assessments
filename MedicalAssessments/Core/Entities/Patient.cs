using Base.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities;

[Index(nameof(Patient.SSID), IsUnique = true)]
public class Patient : EntityObject
{
    public required string SSID { get; set; }

    public string? FirstName { get; set; } = null;

    public string? LastName { get; set; } = null;

    public IList<Examination>? Examinations { get; set; }
}