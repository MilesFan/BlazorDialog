using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorDialog
{
    public static class ServiceHelper
    {
        public static void AddBlazorDialogService(this IServiceCollection services)
        {
            services.AddScoped<IDialogService, DialogService>();
        }
    }
}
