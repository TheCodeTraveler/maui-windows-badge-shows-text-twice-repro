namespace Repro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}

public class App : Application
{
	// CI picks the case; a plain run shows the bug
	public static string Case { get; } = Environment.GetEnvironmentVariable("REPRO_CASE") ?? "text-badge";

	protected override Window CreateWindow(IActivationState? activationState)
	{
		UserAppTheme = AppTheme.Light;

		var item = Case switch
		{
			"text-badge" => new ToolbarItem { Text = "Notes", BadgeText = "3" },
			"text-dot" => new ToolbarItem { Text = "Notes", BadgeText = "" },
			"text-no-badge" => new ToolbarItem { Text = "Notes" },
			"icon-badge" => new ToolbarItem { Text = "Notes", BadgeText = "3", IconImageSource = "note.png" },
			_ => throw new ArgumentException($"Unknown case: {Case}")
		};

		var page = new ContentPage
		{
			Title = "Repro",
			Content = new Label { Text = Case, Margin = 20 },
			ToolbarItems = { item }
		};

		var window = new Window(new NavigationPage(page)) { X = 100, Y = 100, Width = 700, Height = 450 };
		page.Loaded += async (_, _) => await Probe.Report(window, Case);

		return window;
	}
}
