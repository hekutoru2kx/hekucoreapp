using System.ComponentModel.DataAnnotations.Schema;
using Hekucoreapp.Domain.Common;

namespace Hekucoreapp.Domain.Household.Entities;

// Base of every record a phone can create or change without network. The phone chooses the Id, a
// deletion is only marked (so the other phones hear about it), and Version reveals conflicts.
public abstract class HouseholdEntity : AuditableEntity, ISoftDeletable, IVersioned, IHouseholdChange
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("version")]
    public int Version { get; set; }

    [Column("is_deleted")]
    public bool IsDeleted { get; set; }

    [Column("deleted_at")]
    public DateTime? DeletedAt { get; set; }

    [Column("change_number")]
    public long ChangeNumber { get; set; }
}
