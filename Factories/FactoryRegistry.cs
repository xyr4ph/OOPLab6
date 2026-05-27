namespace OOPLab6.Factories
{
    public class FactoryRegistry
    {
        private readonly List<IFiguraFactory> _factories = [];

        public FactoryRegistry()
        {
            Register(new TochkaFactory());
            Register(new LiniyaFactory());
            Register(new OtrezokFactory());
            Register(new EllipsFactory());
            Register(new KrugFactory());
            Register(new PryamougolnikFactory());
            Register(new TreugolnikFactory());
            Register(new RombFactory());
        }

        public void Register(IFiguraFactory factory) => _factories.Add(factory);

        public IReadOnlyList<IFiguraFactory> Factories => _factories;
    }
}