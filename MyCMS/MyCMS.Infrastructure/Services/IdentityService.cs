using Microsoft.AspNetCore.Components.Authorization;
using MyCMS.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace MyCMS.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly AuthenticationStateProvider _authState;

        public IdentityService(AuthenticationStateProvider authState) => _authState = authState;

        public async Task<string> GetUserIdAsync()
        {
            var state = await _authState.GetAuthenticationStateAsync();
            return state.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
        }
    }
}
