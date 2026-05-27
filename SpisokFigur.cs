using OOPLab6.Models;
using OOPLab6.Observers;

namespace OOPLab6
{
    /// <summary>
    /// Observable list of figures. Supports adding observers that are notified on every change.
    /// </summary>
    public class SpisokFigur
    {
        private readonly List<Figura> _figury = [];
        private readonly List<IFiguraListObserver> _observers = [];

        public IReadOnlyList<Figura> Figury => _figury;

        public int Kolichestvo => _figury.Count;

        /// <summary>
        /// Attaches an observer to this figure list.
        /// </summary>
        public void Subscribe(IFiguraListObserver observer)
        {
            if (observer != null && !_observers.Contains(observer))
                _observers.Add(observer);
        }

        /// <summary>
        /// Detaches an observer from this figure list.
        /// </summary>
        public void Unsubscribe(IFiguraListObserver observer)
        {
            _observers.Remove(observer);
        }

        /// <summary>
        /// Notifies all attached observers that the list has changed.
        /// </summary>
        private void Notify()
        {
            foreach (var observer in _observers)
                observer.OnFiguraListChanged(this);
        }

        public void Dobavit(Figura f)
        {
            if (f != null)
            {
                _figury.Add(f);
                Notify();
            }
        }

        public bool UdalitPosledniyu()
        {
            if (_figury.Count == 0) return false;
            _figury.RemoveAt(_figury.Count - 1);
            Notify();
            return true;
        }

        public void Ochistit()
        {
            _figury.Clear();
            Notify();
        }
    }
}