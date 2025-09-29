using CommunityToolkit.Mvvm.Messaging.Messages;

namespace SmartHouse.Messages
{
    public class EventsUpdatedMessage : ValueChangedMessage<bool>
    {
        public EventsUpdatedMessage(bool value) : base(value)
        {
        }
    }
}