using OOPLab6.Models;

namespace OOPLab6.Commands
{
    /// <summary>
    /// Command that clears the canvas. Undo restores the previous figures.
    /// </summary>
    public class ClearCanvasCommand : ICommand
    {
        private readonly SpisokFigur _spisok;
        private readonly List<Figura> _backup = [];

        public ClearCanvasCommand(SpisokFigur spisok)
        {
            _spisok = spisok;
        }

        public void Execute()
        {
            _backup.Clear();
            _backup.AddRange(_spisok.Figury);
            _spisok.Ochistit();
        }

        public void Undo()
        {
            foreach (var figura in _backup)
                _spisok.Dobavit(figura);
        }
    }
}