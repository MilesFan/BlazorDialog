using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace BlazorDialog
{
    public class DialogService: IDialogService
    {
        private readonly IJSRuntime _js;
        public DialogService(IJSRuntime js)
        {
            _js = js;
        }
        private class DialogItem
        {
            public Guid Id { get; init; }
            public required RenderFragment RenderFragment { get; init; }
            public ElementReference elementReference { get; set; } = default!;
            public bool Activated { get; set; }
        }

        private List<DialogItem> dialogItems = new List<DialogItem>();

        public void Show(RenderFragment renderFragment)
        {
            var id = Guid.NewGuid();
            dialogItems.Add(
                new DialogItem
                {
                    Id = id,
                    RenderFragment = WrapInDialog(renderFragment, id)
                }
            );
            OnChange?.Invoke(null, EventArgs.Empty);
        }
        public void Show<T>() where T:IComponent
        {
            var id = Guid.NewGuid();
            dialogItems.Add(
                new DialogItem
                {
                    Id = id,
                    RenderFragment = WrapInDialog<T>(id)
                }
            );
            OnChange?.Invoke(null, EventArgs.Empty);
        }
        private RenderFragment WrapInDialog(RenderFragment content, Guid id) => builder =>
        {
            builder.OpenElement(0, "dialog");
            builder.AddAttribute(1, "id", $"dialog_{id}");
            builder.AddAttribute(2, "style", "margin:0; padding:0; top: 50vh; left: 50vw; transform: translate(-50%, -50%); border: 1px solid #c5c4c4; outline: none; border-radius: 8px; overflow: hidden; box-shadow: 2px 2px 6px #00000020;");
            builder.OpenElement(3, "div");
            builder.AddAttribute(4, "style", $"display:flex; justify-content: end; width: 100%; background-color:#00000020; border-bottom: 1px solid #c5c4c4;");
            builder.OpenElement(5, "button");
            builder.AddAttribute(6, "style", $"border: none; outline:none; background-color:transparent; padding: 4px; line-height: 1; cursor:pointer;");
            builder.AddAttribute(7, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, ()=>DestroyDialog(id)));
            builder.AddContent(8, "✖");
            builder.CloseComponent();
            builder.CloseComponent();
            builder.OpenElement(9, "div");
            builder.AddAttribute(10, "style", "margin:0; padding:10px;");
            builder.AddContent(11, content);
            builder.CloseComponent();
            builder.CloseComponent();
        };
        private RenderFragment WrapInDialog<T>(Guid id) where T:IComponent => builder =>
        {
            builder.OpenElement(0, "dialog");
            builder.AddAttribute(1, "id", $"dialog_{id}");
            builder.AddAttribute(2, "style", "margin:0; padding:0; top: 50vh; left: 50vw; transform: translate(-50%, -50%); border: 1px solid #c5c4c4; outline: none; border-radius: 8px; overflow: hidden; box-shadow: 2px 2px 6px #00000020;");
            builder.OpenElement(3, "div");
            builder.AddAttribute(4, "style", $"display:flex; justify-content: end; width: 100%; background-color:#00000020; border-bottom: 1px solid #c5c4c4;");
            builder.OpenElement(5, "button");
            builder.AddAttribute(6, "style", $"border: none; outline:none; background-color:transparent; padding: 4px; line-height: 1; cursor:pointer;");
            builder.AddAttribute(7, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => DestroyDialog(id)));
            builder.AddContent(8, "✖");
            builder.CloseComponent();
            builder.CloseComponent();
            builder.OpenElement(9, "div");
            builder.AddAttribute(10, "style", "margin:0; padding:10px;");
            builder.OpenComponent<T>(11);
            builder.CloseComponent();
            builder.CloseComponent();
            builder.CloseComponent();
        };
        private async Task DestroyDialog(Guid Id)
        {
            for (int i = dialogItems.Count-1; i >= 0; i--)
            {
                if (dialogItems[i].Id == Id)
                {
                    dialogItems.RemoveAt(i);
                    OnChange?.Invoke(null, EventArgs.Empty);
                    break;
                }
            }
        }
        public RenderFragment Render() => builder =>
        {
            for (int i = 0; i < dialogItems.Count; i++)
            {
#pragma warning disable ASP0006 // Do not use non-literal sequence numbers
                builder.AddContent(i, dialogItems[i].RenderFragment);
#pragma warning restore ASP0006 // Do not use non-literal sequence numbers
            }
        };

        public event EventHandler? OnChange;
        public async Task ShowDialog()
        {
            for (int i = 0; i < dialogItems.Count; i++)
            {
                if (dialogItems[i].Activated) continue;
                _ = _js.InvokeVoidAsync("eval", $"document.getElementById('dialog_{dialogItems[i].Id}').show()");
                dialogItems[i].Activated = true;
            }
        }
    }
}
