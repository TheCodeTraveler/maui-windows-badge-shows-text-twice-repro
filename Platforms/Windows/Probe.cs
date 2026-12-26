using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Rect = Windows.Foundation.Rect;

namespace Repro;

// Only for CI: writes which text blocks show the item's text and where the badge is, to the file in REPRO_LOG
static class Probe
{
	public static async Task Report(Microsoft.Maui.Controls.Window window, string reproCase)
	{
		await Task.Delay(TimeSpan.FromSeconds(4));

		if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window { Content: UIElement root })
		{
			throw new InvalidOperationException("No window content");
		}

		Write($"case={reproCase} scale={Number(root.XamlRoot.RasterizationScale)}");

		foreach (var textBlock in FindAll<TextBlock>(root).Where(textBlock => textBlock.Text is "Notes"))
		{
			Write($"TEXTBLOCK name='{textBlock.Name}' isShown={IsShown(textBlock)} bounds={Bounds(textBlock, root)}");

			var depth = 0;
			for (var parent = VisualTreeHelper.GetParent(textBlock); parent is FrameworkElement element && element is not CommandBar; parent = VisualTreeHelper.GetParent(parent))
			{
				Write($"ANCESTOR {++depth} {element.GetType().Name} name='{element.Name}'");
			}
		}

		foreach (var badge in FindAll<InfoBadge>(root))
		{
			Write($"BADGE width={Number(badge.ActualWidth)} height={Number(badge.ActualHeight)} bounds={Bounds(badge, root)}");
		}

		Write("READY");
	}

	static bool IsShown(FrameworkElement element)
	{
		if (element.ActualWidth is 0 || element.ActualHeight is 0)
		{
			return false;
		}

		for (DependencyObject current = element; current is UIElement ancestor; current = VisualTreeHelper.GetParent(current))
		{
			if (ancestor.Visibility is Microsoft.UI.Xaml.Visibility.Collapsed || ancestor.Opacity is 0)
			{
				return false;
			}
		}

		return true;
	}

	static IEnumerable<T> FindAll<T>(DependencyObject parent)
	{
		for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
		{
			var child = VisualTreeHelper.GetChild(parent, index);
			if (child is T match)
			{
				yield return match;
			}

			foreach (var descendant in FindAll<T>(child))
			{
				yield return descendant;
			}
		}
	}

	static string Bounds(FrameworkElement element, UIElement root) =>
		Format(element.TransformToVisual(root).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight)));

	static string Format(Rect rect) => $"x:{Number(rect.X)},y:{Number(rect.Y)},w:{Number(rect.Width)},h:{Number(rect.Height)}";

	static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);

	static void Write(string line)
	{
		if (Environment.GetEnvironmentVariable("REPRO_LOG") is string path)
		{
			File.AppendAllText(path, line + Environment.NewLine);
		}
	}
}
