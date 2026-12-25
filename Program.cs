// Plain .NET MAUI in a console app: the code at fault is cross-platform, so no device is needed.
using System.ComponentModel;
using System.Reflection;
using Repro;

DispatcherProvider.SetCurrent(new InlineDispatcherProvider());

var repro = args is [var first, ..] ? first : "bug";
Console.WriteLine($".NET MAUI {typeof(Shell).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");

var isAsExpected = repro switch
{
	"bug" => IsBackButtonEnabledWhileBusy(new BoundPage()) & IsBackButtonEnabledWhileBusy(new LiteralPage()),
	"control" => !IsBackButtonEnabledWhileBusy(new ControlPage()) & !IsButtonEnabledWhileBusy(new ControlPage()),
	"fix" => !IsBackButtonEnabledWhileBusy(new CanExecutePage()),
	_ => throw new ArgumentException("Use bug, control or fix.")
};

Console.WriteLine($"{repro}: {(isAsExpected ? "as expected" : "NOT as expected")}");
return isAsExpected ? 0 : 1;

static bool IsBackButtonEnabledWhileBusy(ContentPage page)
{
	page.BindingContext = new ViewModel { IsNotBusy = false };

	var isEnabled = Shell.GetBackButtonBehavior(page).IsEnabled;
	Console.WriteLine($"{page.GetType().Name}, IsNotBusy is False: BackButtonBehavior.IsEnabled = {isEnabled}");
	return isEnabled;
}

static bool IsButtonEnabledWhileBusy(ContentPage page)
{
	page.BindingContext = new ViewModel { IsNotBusy = false };

	var isEnabled = ((Button)page.Content).IsEnabled;
	Console.WriteLine($"{page.GetType().Name}, IsNotBusy is False: Button.IsEnabled = {isEnabled}");
	return isEnabled;
}

namespace Repro
{
	public partial class BoundPage : ContentPage
	{
		public BoundPage() => InitializeComponent();
	}

	public partial class LiteralPage : ContentPage
	{
		public LiteralPage() => InitializeComponent();
	}

	public partial class ControlPage : ContentPage
	{
		public ControlPage() => InitializeComponent();
	}

	public partial class CanExecutePage : ContentPage
	{
		public CanExecutePage() => InitializeComponent();
	}

	public sealed class ViewModel : INotifyPropertyChanged
	{
		bool isNotBusy = true;

		public ViewModel() => CommandWithCanExecute = new Command(static () => { }, () => IsNotBusy);

		public event PropertyChangedEventHandler? PropertyChanged;

		public Command Command { get; } = new(static () => { });

		public Command CommandWithCanExecute { get; }

		public bool IsNotBusy
		{
			get => isNotBusy;
			set
			{
				isNotBusy = value;
				PropertyChanged?.Invoke(this, new(nameof(IsNotBusy)));
				CommandWithCanExecute.ChangeCanExecute();
			}
		}
	}
}
