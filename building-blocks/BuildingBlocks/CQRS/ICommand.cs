using MediatR;

namespace BuildingBlocks.CQRS;

public interface ICommand : ICommand<Unit> // Represents a command that does not return a response (Response dönmeyen command’leri temsil eder) Unit == void
{
}

public interface ICommand<out TResponse> : IRequest<TResponse> 
// Represents a command that performs an action and returns a response(
//) Bir işlem yapan ve geriye bir sonuç dönen command’leri temsil eder)
{
}