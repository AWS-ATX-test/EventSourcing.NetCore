using Core.Ids;
using Marten;

namespace Core.Marten.Ids;

public class MartenIdGenerator(IDocumentSession documentSession): IIdGenerator
{
    private readonly IDocumentSession documentSession = documentSession ?? throw new ArgumentNullException(nameof(documentSession));

    public Guid New() => Guid.CreateVersion7();
}
