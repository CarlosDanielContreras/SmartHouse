using CommunityToolkit.Mvvm.Messaging.Messages;

namespace SmartHouse.Messages
{
    public class LightsUpdatedMessage : ValueChangedMessage<bool>
    {
        public LightsUpdatedMessage(bool value) : base(value)
        {
        }
    }
}