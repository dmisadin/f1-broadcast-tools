namespace F1GameDataParser.Widgets;

public interface IWidget<out TViewModel>
    where TViewModel : class
{
    string Key { get; }
    TViewModel? GetViewModel();
}
