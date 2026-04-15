namespace WebApp.Pages
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class RequestIdDemoModel : PageModel
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public string CurrentHttpRequestId { get; private set; }

        public RequestIdDemoModel(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnGet()
        {
            CurrentHttpRequestId = HttpRequestIdEnricher.TryGetCurrentHttpRequestId();
        }
    }
}