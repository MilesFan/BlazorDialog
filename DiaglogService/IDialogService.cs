using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorDialog
{
    public interface IDialogService
    {
        public void Show(RenderFragment renderFragment);
        public void Show<T>() where T : IComponent;
        internal RenderFragment Render();
        internal Task ShowDialog();
        internal event EventHandler? OnChange;
    }
}
