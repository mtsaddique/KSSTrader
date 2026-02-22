using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Text.Json;

namespace KSSTrader.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public RoleAuthorizeAttribute(params string[] roles)
        {
            _allowedRoles = roles.Length > 0 ? roles : new string[] { }; // empty means any logged-in user
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var sessionUserJson = context.HttpContext.Session.GetString("CurrentUser");

            // Agar login hi nahi hai
            if (string.IsNullOrEmpty(sessionUserJson))
            {
                context.Result = new RedirectToActionResult("Login", "Login", null);
                return;
            }

            try
            {
                var sessionUser = JsonSerializer.Deserialize<SessionUser>(sessionUserJson);

                // Agar roles specify kiye hain aur user ka role match nahi karta
                if (_allowedRoles.Length > 0 && (sessionUser == null || !_allowedRoles.Contains(sessionUser.Role, StringComparer.OrdinalIgnoreCase)))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Login", null);
                    return;
                }
            }
            catch
            {
                // Corrupt session
                context.HttpContext.Session.Clear();
                context.Result = new RedirectToActionResult("Login", "Login", null);
            }
        }
    }

    // Session mein store hone wala user object
    public class SessionUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}