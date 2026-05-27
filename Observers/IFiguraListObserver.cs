namespace OOPLab6.Observers
{
    /// <summary>
    /// Observer interface for the figure list. Implementers receive notifications when the list changes.
    /// </summary>
    public interface IFiguraListObserver
    {
        /// <summary>
        /// Called whenever the observed figure list is modified.
        /// </summary>
        /// <param name="sender">The figure list that changed.</param>
        void OnFiguraListChanged(SpisokFigur sender);
    }
}