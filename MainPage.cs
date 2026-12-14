namespace RefreshViewDrawCrashRepro;

// The RefreshView shares its parent Grid with a second child. Its Command replaces the Grid's children
// synchronously, before its first await, like a state container that shows a "loading" view as soon as
// a refresh starts.
public sealed class MainPage : ContentPage
{
	readonly Grid _host = new();
	readonly RefreshView _refreshView;
	readonly Label _secondChild;
	readonly Label _loading;
	readonly Switch _secondChildSwitch;

	public MainPage()
	{
		_refreshView = new RefreshView
		{
			Content = new CollectionView
			{
				ItemsSource = Enumerable.Range(1, 40).Select(i => $"Item {i}").ToList(),
			},
		};
		_refreshView.Command = new Command(Refresh);

		_secondChild = new Label
		{
			Text = "Second child of the same Grid",
			BackgroundColor = Colors.LightYellow,
			Padding = 8,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.End,
			InputTransparent = true,
		};

		_loading = new Label
		{
			Text = "Loading...",
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
		};

		_secondChildSwitch = new Switch { IsToggled = true };
		_secondChildSwitch.Toggled += (_, _) => ShowContent();

		var header = new HorizontalStackLayout
		{
			Spacing = 8,
			Children =
			{
				new Label { Text = "Second child after the RefreshView", VerticalOptions = LayoutOptions.Center },
				_secondChildSwitch,
			},
		};

		Grid.SetRow(_host, 1);
		Content = new Grid
		{
			RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) },
			Padding = new Thickness(16, 8),
			Children = { header, _host },
		};

		ShowContent();
	}

	async void Refresh()
	{
		// Runs synchronously inside RefreshView.Command.Execute, which MAUI calls from SwipeRefreshLayout's
		// OnRefresh, while the Grid is still drawing its children.
		Console.WriteLine($"RefreshRepro: command executed (second child: {_secondChildSwitch.IsToggled})");
		_host.Children.Clear();
		_host.Children.Add(_loading);

		await Task.Delay(2000);

		_refreshView.IsRefreshing = false;
		ShowContent();
	}

	void ShowContent()
	{
		_host.Children.Clear();
		_host.Children.Add(_refreshView);
		if (_secondChildSwitch.IsToggled)
			_host.Children.Add(_secondChild);
	}
}
