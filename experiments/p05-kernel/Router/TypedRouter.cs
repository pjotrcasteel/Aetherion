using Aetherion.Experiments.Kernel.Contracts;

namespace Aetherion.Experiments.Kernel.Router;

// Disposable single-threaded feasibility router. No production lifecycle or concurrency policy.
public sealed class TypedRouter : IQueryBus
{
    private readonly Dictionary<Type, Delegate> commands = new();
    private readonly Dictionary<Type, Delegate> queries = new();
    private readonly Dictionary<Type, Delegate> events = new();
    private bool sealedRoutes;
    private bool executing;
    private bool faulted;

    public void RegisterCommand<T, E>(Func<T, Outcome<E>> handler) where T : struct where E : struct =>
        Register(commands, typeof(T), handler);

    public void RegisterQuery<T, R>(Func<T, R> handler) where T : struct where R : struct =>
        Register(queries, typeof(T), handler);

    public void Subscribe<E>(Action<E> handler) where E : struct
    {
        EnsureMutable();
        ArgumentNullException.ThrowIfNull(handler);
        events.TryGetValue(typeof(E), out var prior);
        events[typeof(E)] = Delegate.Combine(prior, handler);
    }

    private void Register(Dictionary<Type, Delegate> routes, Type key, Delegate handler)
    {
        EnsureMutable();
        ArgumentNullException.ThrowIfNull(handler);
        if (!routes.TryAdd(key, handler))
        {
            throw new InvalidOperationException("Ambiguous route: " + key.Name);
        }
    }

    public void Seal<TCommand, TEvent, TQuery, TResult>()
        where TCommand : struct where TEvent : struct where TQuery : struct where TResult : struct
    {
        EnsureMutable();
        _ = Resolve<Func<TCommand, Outcome<TEvent>>>(commands, typeof(TCommand));
        _ = Resolve<Func<TQuery, TResult>>(queries, typeof(TQuery));
        sealedRoutes = true;
    }

    private void EnsureMutable()
    {
        if (sealedRoutes)
        {
            throw new InvalidOperationException("Routes already sealed.");
        }
    }

    private void EnsureActive()
    {
        if (!sealedRoutes || faulted)
        {
            throw new InvalidOperationException("Router is not active.");
        }
    }

    private static T Resolve<T>(Dictionary<Type, Delegate> routes, Type key) where T : Delegate =>
        routes.TryGetValue(key, out var handler) && handler is T typed
            ? typed : throw new InvalidOperationException("Missing or incompatible route: " + key.Name);

    public R Query<T, R>(T query) where T : struct where R : struct
    {
        EnsureActive();
        return Resolve<Func<T, R>>(queries, typeof(T))(query);
    }

    public Outcome<E> Send<T, E>(T command) where T : struct where E : struct
    {
        EnsureActive();
        if (executing)
        {
            throw new InvalidOperationException("Recursive command execution is not supported.");
        }

        var handler = Resolve<Func<T, Outcome<E>>>(commands, typeof(T));
        executing = true;
        try
        {
            var outcome = handler(command);
            if (outcome.Completed && events.TryGetValue(typeof(E), out var subscribers))
            {
                ((Action<E>)subscribers)(outcome.Event);
            }
            return outcome;
        }
        catch
        {
            // A handler may already have committed. Stop rather than imply rollback.
            faulted = true;
            throw;
        }
        finally
        {
            executing = false;
        }
    }
}
