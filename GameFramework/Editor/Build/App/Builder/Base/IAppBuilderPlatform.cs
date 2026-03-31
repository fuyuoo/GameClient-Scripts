namespace GameFrameworkEditor
{
	public interface IAppBuilderPlatform : IBuilderBase
	{
		void OnPreBuild();

		AppBuilderResult OnBuild();

		void OnPostBuild();
	}
}