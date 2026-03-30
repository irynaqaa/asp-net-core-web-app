using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YourNamespace.Services; // Adjust with the actual namespace

namespace YourNamespace.Controllers
{{
    public class SessionController : ControllerBase
    {{
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {{
            _sessionService = sessionService;
        }}

        [HttpPost]
        public IActionResult StartSession()
        {{
            if (!HttpContext.Session.IsAvailable)
            {{
                return BadRequest("Session is not available.");
            }}

            HttpContext.Session.SetString("UserId", null);
            HttpContext.Session.SetString("UserRole", "Guest");
            var sessionId = Guid.NewGuid().ToString();
            HttpContext.Session.SetString("SessionId", sessionId);
            HttpContext.Session.SetString("StartTime", DateTime.UtcNow.ToString());

            // Log session start event
            // Assume we have a logging service to log the event here

            return Ok("Session started successfully.");
        }}

        [HttpPost]
        public IActionResult Session_End()
        {{
            var sessionId = HttpContext.Session.GetString("SessionId");
            if (string.IsNullOrEmpty(sessionId))
            {{
                return NotFound("Session not found.");
            }}

            try
            {{
                _sessionService.CleanupSession(sessionId);
                return Ok();
            }}
            catch (Exception)
            {{
                return StatusCode(500, "An error occurred while ending the session.");
            }}
        }}
    }}
}}
