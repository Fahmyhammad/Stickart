namespace StickartApp.Services
{
    public class SharedStateService
    {
        public event Action OnChange;
        private int _cartItemCount;

        public int CartItemCount
        {
            get => _cartItemCount;
            set
            {
                _cartItemCount = value;
                NotifyStateChanged(); 
            }
        }

        public void NotifyStateChanged() => OnChange?.Invoke();
    }
}
