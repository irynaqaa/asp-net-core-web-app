using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Pages.Logging
{
    public class EditModel : PageModel
    {
        private readonly ILogger<EditModel> _logger;
        private readonly ILoggingConfigurationService _loggingConfigurationService;

        public EditModel(ILogger<EditModel> logger, ILoggingConfigurationService loggingConfigurationService)
        {
            _logger = logger;
            _loggingConfigurationService = loggingConfigurationService;
        }

        [BindProperty]
        public bool LoggingEnabled { get; set; }

        [BindProperty]
        [Required]
        public string LogLevel { get; set; }

        [BindProperty]
        public string FormDataLoggingStrategy { get; set; }

        public void OnGet()
        {
            var config = _loggingConfigurationService.GetCurrentConfiguration();
            LoggingEnabled = config.LoggingEnabled;
            LogLevel = config.LogLevel;
            FormDataLoggingStrategy = config.FormDataLoggingStrategy;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var config = new LoggingConfiguration
                {
                    LoggingEnabled = LoggingEnabled,
                    LogLevel = LogLevel,
                    FormDataLoggingStrategy = FormDataLoggingStrategy
                };

                _loggingConfigurationService.UpdateConfiguration(config);
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating logging configuration");
                ModelState.AddModelError(string.Empty, "An error occurred while updating the logging configuration.");
                return Page();
            }
        }
    }

    public interface ILoggingConfigurationService
    {
        LoggingConfiguration GetCurrentConfiguration();
        void UpdateConfiguration(LoggingConfiguration config);
    }

    public class LoggingConfiguration
    {
        public bool LoggingEnabled { get; set; }
        public string LogLevel { get; set; }
        public string FormDataLoggingStrategy { get; set; }
    }
}