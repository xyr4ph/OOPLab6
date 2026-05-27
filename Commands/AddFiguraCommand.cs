using OOPLab6.Models;

namespace OOPLab6.Commands
{
    /// <summary>
    /// Command that adds a figure to the figure list. Supports undo by removing the figure.
    /// </summary>
    public class AddFiguraCommand : ICommand
    {
        private readonly SpisokFigur _spisok;
        private readonly Figura _figura;

        public AddFiguraCommand(SpisokFigur spisok, Figura figura)
        {
            _spisok = spisok;
            _figura = figura;
        }

        public void Execute() => _spisok.Dobavit(_figura);

        public void Undo() => _spisok.UdalitPosledniyu();
    }
}