namespace Mozo.Model
{
    public class EventArgsModel : EventArgs
    {
        public object? Model { get; set; }
        public object? ModelParent { get; set; }

    }
}
