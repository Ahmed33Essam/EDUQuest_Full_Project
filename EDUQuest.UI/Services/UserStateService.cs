using Microsoft.JSInterop;

namespace EDUQuest.UI.Services
{
    public class UserStateService
    {
        private readonly IJSRuntime _js;
        private string? _cachedToken;

        public event Action? OnChange;

        public UserStateService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var token = await GetTokenAsync();
            return !string.IsNullOrWhiteSpace(token);
        }

        public async Task LoginAsync(string token)
        {
            _cachedToken = token;
            await _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
            NotifyStateChanged();
        }

        public async Task LogoutAsync()
        {
            _cachedToken = null;
            await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            NotifyStateChanged();
        }

        public async Task<string?> GetTokenAsync()
        {
            if (_cachedToken is not null)
                return _cachedToken;

            _cachedToken = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
            return _cachedToken;
        }

        public bool IsLoggedIn => !string.IsNullOrWhiteSpace(_cachedToken);

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
