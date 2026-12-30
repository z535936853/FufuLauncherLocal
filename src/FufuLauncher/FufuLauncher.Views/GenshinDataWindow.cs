using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading.Tasks;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class GenshinDataWindow : WindowEx, IComponentConnector
{
	private bool _isFirstActivation = true;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public GenshinViewModel ViewModel { get; }

	public GenshinDataWindow()
	{
		InitializeComponent();
		ViewModel = App.GetService<GenshinViewModel>();
		RootGrid.DataContext = ViewModel;
		base.ExtendsContentIntoTitleBar = true;
		base.AppWindow.Resize(new SizeInt32(1100, 720));
		this.CenterOnScreen();
		base.Activated += GenshinDataWindow_Activated;
		base.Closed += delegate
		{
			ViewModel.Dispose();
		};
	}

	private async void GenshinDataWindow_Activated(object sender, WindowActivatedEventArgs args)
	{
		if (_isFirstActivation && args.WindowActivationState != WindowActivationState.Deactivated)
		{
			_isFirstActivation = false;
			await TryLoadDataAsync();
		}
	}

	private async void RootGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (_isFirstActivation)
		{
			_isFirstActivation = false;
			await TryLoadDataAsync();
		}
	}

	private async Task TryLoadDataAsync()
	{
		if (ViewModel.LoadDataCommand.CanExecute(null))
		{
			await ViewModel.LoadDataCommand.ExecuteAsync(null);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/GenshinDataWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			RootGrid = target.As<Grid>();
			RootGrid.Loaded += RootGrid_Loaded;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
