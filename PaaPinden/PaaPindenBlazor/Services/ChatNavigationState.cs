namespace PaaPindenBlazor.Services
{
    public class ChatNavigationState
    {
        private string? _receiverUserId;

        public void SetReceiverUserId(string userId)
        {
            _receiverUserId = userId;
        }

        public string? TakeReceiverUserId()
        {
            string? receiverUserId = _receiverUserId;
            _receiverUserId = null;
            return receiverUserId;
        }
    }
}
