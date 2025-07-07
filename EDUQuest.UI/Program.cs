using EDUQuest.Application.Services;
using EDUQuest.UI;
using EDUQuest.UI.Pages;
using EDUQuest.UI.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.JSInterop;
using MudBlazor;
using MudBlazor.Services;
using System.Net.Http.Json;

namespace EDUQuest.UI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Load appsettings.json
            var tempClient = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
            var settings = await tempClient.GetFromJsonAsync<AppSettings>("appsettings.json")
                           ?? throw new Exception("appsettings.json not found or malformed.");

            if (string.IsNullOrWhiteSpace(settings.IP))
                throw new Exception("IP not configured in appsettings.json");

            builder.Services.AddSingleton(settings);

            // Auth handler to inject token in request headers
            builder.Services.AddScoped<AuthHeaderHandler>();

            builder.Services.AddScoped(sp =>
            {
                var handler = sp.GetRequiredService<AuthHeaderHandler>();
                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(settings.IP)
                };
            });

            // Core services
            builder.Services.AddScoped<CourseService>();
            builder.Services.AddScoped<IEnrollmentService, EnorllmentService>();
            builder.Services.AddScoped<IRatingService, RatingService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ILessonService, LessonService>();
            builder.Services.AddScoped<IQuizService, QuizService>();
            builder.Services.AddScoped<CourseMaterialService>();
            builder.Services.AddScoped<UserStateService>();


            // Authentication
            builder.Services.AddAuthorizationCore(); // enable [Authorize]
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
                sp.GetRequiredService<CustomAuthStateProvider>());

            // Form upload size limit
            builder.Services.Configure<FormOptions>(o =>
                o.MultipartBodyLengthLimit = 4294967295); // 4 Gb

            builder.Services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
                config.SnackbarConfiguration.PreventDuplicates = false;
                config.SnackbarConfiguration.NewestOnTop = false;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 3000;
                config.SnackbarConfiguration.HideTransitionDuration = 500;
                config.SnackbarConfiguration.ShowTransitionDuration = 500;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
            });


            await builder.Build().RunAsync();
        }
    }
}
