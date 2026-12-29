using System.ComponentModel.DataAnnotations.Schema;
using Hekucoreapp.Domain.Common;
using Hekucoreapp.Domain.Household.Enums;

namespace Hekucoreapp.Domain.Household.Entities;

// Only periods that were closed at least once have a row: a period without one is open. The code
// itself is the key, so two phones that use a new month offline can't create it twice.
[Table("ledger_periods")]
public class LedgerPeriod : AuditableEntity, IVersioned, IHouseholdChange
{
    // Year and month as one number: 202612.
    [Column("code")]
    public int Code { get; set; }

    [Column("status")]
    public LedgerPeriodStatus Status { get; set; }

    [Column("closed_at")]
    public DateTime? ClosedAt { get; set; }

    [Column("version")]
    public int Version { get; set; }

    [Column("change_number")]
    public long ChangeNumber { get; set; }
}
