using System.Reactive.Disposables;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TradingChart.UI.ViewModels.Base;

/// <summary>
/// Base class for all ViewModels. Provides IDisposable via CompositeDisposable
/// so that Rx subscriptions are cleaned up when the ViewModel is disposed.
/// </summary>
public abstract class ViewModelBase : ObservableObject, IDisposable
{
    /// <summary>Composite bag of all Rx subscriptions owned by this ViewModel.</summary>
    protected CompositeDisposable Disposables { get; } = new();

    private bool _disposed;

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Disposables.Dispose();
        OnDispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Override to release additional resources.</summary>
    protected virtual void OnDispose() { }
}

/// <summary>Extension methods for adding disposables to a <see cref="CompositeDisposable"/>.</summary>
public static class DisposableExtensions
{
    /// <summary>Adds <paramref name="disposable"/> to <paramref name="composite"/> and returns it.</summary>
    public static T AddTo<T>(this T disposable, CompositeDisposable composite)
        where T : IDisposable
    {
        composite.Add(disposable);
        return disposable;
    }
}
