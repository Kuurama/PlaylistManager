using PlaylistManager.AffinityPatches;
using Zenject;
using PlaylistManager.UI;
using PlaylistManager.Managers;
using PlaylistManager.Configuration;

namespace PlaylistManager.Installers
{
    internal class PlaylistManagerMenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<LevelDetailButtonsViewController>().AsSingle();
            Container.BindInterfacesAndSelfTo<AddPlaylistModalController>().AsSingle();
            Container.BindInterfacesTo<PlaylistDetailViewButtonsController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlaylistDetailsViewController>().AsSingle();
            Container.BindInterfacesAndSelfTo<ImageSelectionModalController>().AsSingle();
            Container.BindInterfacesAndSelfTo<PopupModalsController>().AsSingle();

            Container.BindInterfacesAndSelfTo<PlaylistDownloaderViewController>().FromNewComponentOnNewGameObject().AsSingle();
            Container.BindInterfacesTo<PlaylistViewButtonsController>().AsSingle();

            Container.BindInterfacesAndSelfTo<PlaylistManagerFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle();
            Container.Bind<SettingsViewController>().FromNewComponentAsViewController().AsSingle();
            Container.Bind<ChangelogViewController>().FromNewComponentAsViewController().AsSingle();
            Container.BindInterfacesAndSelfTo<ContributorsViewController>().FromNewComponentAsViewController().AsSingle();

            Container.BindInterfacesAndSelfTo<PlaylistUpdater>().AsSingle();
            Container.BindInterfacesAndSelfTo<DifficultyHighlighter>().AsSingle();

            Container.BindInterfacesTo<RefreshButtonUI>().AsSingle();

            Container.BindInterfacesTo<LevelCollectionCellSetDataPatch>().AsSingle();
            Container.BindInterfacesAndSelfTo<AnnotatedBeatmapLevelCollectionsUIPatches>().AsSingle();
            Container.BindInterfacesTo<PlaylistGridScrollController>().AsSingle();
            Container.BindInterfacesTo<PlaylistGridFocus>().AsSingle();

            Container.BindInterfacesTo<PlaylistUIManager>().AsSingle();
            Container.BindInterfacesAndSelfTo<PlaylistDataManager>().AsSingle();

            if (PluginConfig.Instance.FoldersDisabled)
            {
                Container.BindInterfacesTo<AllPacksRefresher>().AsSingle();
            }
            else
            {
                Container.BindInterfacesAndSelfTo<FoldersViewController>().AsSingle();
                Container.BindInterfacesTo<FolderNavigationPatches>().AsSingle();
            }
        }
    }
}
