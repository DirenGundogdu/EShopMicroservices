namespace BuildingBlocks.Domain;
// Abstract because Entity has no standalone domain meaning and should only be inherited (Entity tek başına anlamlı olmadığı ve sadece türetilmesi gerektiği için abstract kullanılmıştır)

public abstract class Entity<TId> // Allows defining the entity's Id type flexibly from the outside using TId (TId ile entity'nin Id tipini dışarıdan esnek şekilde belirlememizi sağlar bunu inglizceye çevir) 
{
    public TId Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
    
    private readonly List<IDomainEvent> _domainEvents = new(); // Holds domain events raised by the entity (Entity tarafından tetiklenen domain event’leri tutar)
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly(); // Exposes domain events as read-only to prevent external modification (Dışarıdan değiştirilmesini engellemek için sadece okunabilir olarak sunar)

    public void AddDomainEvent(IDomainEvent domainEvent) // Adds a new domain event to the entity (Entity'ye yeni bir domain event ekler)
    {
        _domainEvents.Add(domainEvent);
    }
    public void ClearDomainEvents() // Clears all domain events after they are processed (Event’ler işlendiikten sonra tüm domain event’leri temizler)
    {
        _domainEvents.Clear();
    }
}
