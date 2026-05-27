namespace OOPLab6.Commands
{
    /// <summary>
    /// Maintains a stack of executed commands and supports undo operations.
    /// </summary>
    public class CommandHistory
    {
        private readonly Stack<ICommand> _history = new();

        /// <summary>
        /// Executes the given command and pushes it onto the history stack.
        /// </summary>
        public void Execute(ICommand command)
        {
            command.Execute();
            _history.Push(command);
        }

        /// <summary>
        /// Undoes the last executed command if any.
        /// </summary>
        public void Undo()
        {
            if (_history.Count > 0)
                _history.Pop().Undo();
        }

        /// <summary>
        /// Returns true if there are commands that can be undone.
        /// </summary>
        public bool CanUndo => _history.Count > 0;
    }
}