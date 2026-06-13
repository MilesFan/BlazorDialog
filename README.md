# Dialog for Blazor

## Setup:

in Program.cs, add
`builder.Services.AddBlazorDialogService();`

at the bottom of MainLayout.razor, add
`<DialogServiceProvider @rendermode="InteractiveServer" />`

## Usage:

```
@page "/counter"
@rendermode InteractiveServer
@inject IDialogService dialogService

<PageTitle>Counter</PageTitle>

<h1>Counter</h1>

<p role="status">Current count: @currentCount</p>

<button class="btn btn-primary" @onclick="IncrementCount">Click me</button>
<button class="btn btn-primary" @onclick="ShowDialog">Show Dialog</button>
<button class="btn btn-primary" @onclick="ShowWeather">Show Weather</button>

@code {
    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
    }
    void ShowDialog()
    {
        dialogService.Show(
            @<div>
                <p>Hello @currentCount</p>
                <div class="d-flex gap-2">
                    <button @onclick="IncrementCount" class="btn btn-primary btn-sm">Click me</button>
                    <button @onclick="ShowDialog" class="btn btn-primary btn-sm">Show Another Dialog</button>
                </div>
            </div>
        );
    }
    void ShowWeather()
    {
        dialogService.Show<Weather>();
        //or dialogService.Show(@<Weather />);
    }
}
```

