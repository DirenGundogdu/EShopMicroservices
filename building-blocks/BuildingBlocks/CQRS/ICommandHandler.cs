using MediatR;

namespace BuildingBlocks.CQRS;

// Handles commands that do not return a response (Response dönmeyen command’lerin handler’ını temsil eder)
public interface ICommandHandler<in TCommand>
    : ICommandHandler<TCommand, Unit>
    where TCommand : ICommand<Unit>
{
}

// Handles commands that return a response( Bir işlem yapıp geriye sonuç dönen command’lerin handler’ını temsil eder)
public interface ICommandHandler<in TCommand, TResponse>
    : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
    where TResponse : notnull
{
}