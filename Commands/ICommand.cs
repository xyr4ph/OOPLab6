namespace OOPLab6.Commands
{
    /// <summary>
    /// Command pattern interface. Encapsulates an action and its reversal.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Performs the command.
        /// </summary>
        void Execute();

        /// <summary>
        /// Reverses the command if supported.
        /// </summary>
        void Undo();
    }
}