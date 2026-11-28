using Microsoft.AspNetCore.Components;

namespace ReMindHealth.Components.Pages
{
    public partial class Home
    {
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                // Show the splash screen for 3 seconds, then continue to the landing page
                await Task.Delay(3000);
                NavigationManager.NavigateTo("/landing", forceLoad: true);
            }
        }
    }
}
