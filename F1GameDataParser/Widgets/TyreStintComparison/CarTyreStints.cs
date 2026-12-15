using F1GameDataParser.ViewModels;

namespace F1GameDataParser.Widgets.TyreStintComparison
{
    public class CarTyreStints
    {
        public DriverBasicDetails? Driver { get; set; }
        public IList<TyreStint> TyreStints { get; set; }
    }
}
