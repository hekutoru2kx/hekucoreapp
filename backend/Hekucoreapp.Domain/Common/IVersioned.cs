namespace Hekucoreapp.Domain.Common;

// The version goes up by one on every save (see HekucoreappDbContext.SaveChangesAsync) and is a
// concurrency token, so a change based on an old copy of the record is noticed instead of
// silently overwriting someone else's change.
public interface IVersioned
{
    int Version { get; set; }
}
