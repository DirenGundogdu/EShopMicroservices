namespace BuildingBlocks.Domain;

public interface IDomainEvent
{
    Guid EventId => Guid.NewGuid(); // Automatically generates a new unique identifier for each event (Her event oluştuğunda otomatik olarak yeni bir benzersiz kimlik üretir)
    DateTime OccurredOn => DateTime.UtcNow; // Automatically sets the current UTC time when the event occurs (Etkinlik gerçekleştiğinde otomatik olarak geçerli UTC zamanını ayarlar)
}