using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ServerApp API 주소 설정 (개발 환경)
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5008") });

await builder.Build().RunAsync();
