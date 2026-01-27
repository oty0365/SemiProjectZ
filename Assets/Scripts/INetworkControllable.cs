public enum VisibleType
{
    OnlyHost,
    OnlyClient,
    Both
}
public interface INetworkControllable
{
    public VisibleType Visibility { get; set;}
    
    public void SetVisibility(VisibleType visibleType)
    {
        Visibility = visibleType;
    }
}
