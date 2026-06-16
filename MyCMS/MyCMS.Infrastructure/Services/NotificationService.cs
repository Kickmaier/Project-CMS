using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Infrastructure.Services
{
    public class NotificationService
    {
        public bool IsApiDown { get; private set; }
        public string? CurrentError { get; set; }
        public static event Action<string> OnError;
        public static event Action? OnStatusChanged;
        public void NotifyError(string message)
        {
            CurrentError = message;
            IsApiDown = true;
            OnError?.Invoke(message);
            OnStatusChanged?.Invoke();
        }

        public void ResetStatus()
        {
            IsApiDown = false;
            OnStatusChanged?.Invoke();
        }
        
    }
}
