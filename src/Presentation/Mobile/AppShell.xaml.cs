using NET_Tutos.Mobile.Services;
using NET_Tutos.Mobile.Views;

namespace NET_Tutos.Mobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("tutorialdetail", typeof(TutorialDetailPage));
		Routing.RegisterRoute("settings", typeof(SettingsPage));
		Routing.RegisterRoute("flashcards", typeof(FlashcardsPage));
		Routing.RegisterRoute("atuschat", typeof(AtusChatPage));
		Routing.RegisterRoute("voicetraining", typeof(VoiceTrainingPage));
		Routing.RegisterRoute("sqlsandbox", typeof(SqlSandboxPage));

		ApplyLocalizedTabTitles();
		MobileLocalizationService.Shared.LanguageChanged += OnLanguageChanged;
	}

	private void OnLanguageChanged(object? sender, EventArgs e)
	{
		if (MainThread.IsMainThread)
		{
			ApplyLocalizedTabTitles();
			return;
		}

		MainThread.BeginInvokeOnMainThread(ApplyLocalizedTabTitles);
	}

	private void ApplyLocalizedTabTitles()
	{
		var loc = MobileLocalizationService.Shared;

		var home = loc.T("Trang chủ", "Home");
		var lessons = loc.T("Bài học", "Lessons");
		var roadmap = loc.T("Lộ trình", "Roadmap");
		var account = loc.T("Tài khoản", "Account");

		HomeTab.Title = home;
		HomeContent.Title = home;

		TutorialsTab.Title = lessons;
		TutorialsContent.Title = lessons;

		RoadmapTab.Title = roadmap;
		RoadmapContent.Title = roadmap;

		AccountTab.Title = account;
		AccountContent.Title = account;
	}
}
