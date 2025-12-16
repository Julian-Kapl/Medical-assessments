namespace Core.Entities;

using Base.Core.Entities;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Name), IsUnique = true)]
public class Doctor : EntityObject
{
    public required string Name { get; set; }

}