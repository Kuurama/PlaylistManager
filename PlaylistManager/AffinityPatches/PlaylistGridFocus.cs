using System;
using System.Collections.Generic;
using SiraUtil.Affinity;
using UnityEngine.EventSystems;
using VRUIControls;
using Zenject;

namespace PlaylistManager.AffinityPatches
{
    /// <summary>
    /// Keeps the custom playlist grid open and interactive until the pointer leaves it.
    /// </summary>
    internal sealed class PlaylistGridFocus : IAffinity, IInitializable, IDisposable
    {
        private readonly SelectLevelCategoryViewController _categories;
        private readonly AnnotatedBeatmapLevelCollectionsViewController _collections;
        private VRGraphicRaycaster _openGrid;

        public PlaylistGridFocus(AnnotatedBeatmapLevelCollectionsViewController collections,
                                 SelectLevelCategoryViewController categories)
        {
            _collections = collections;
            _categories = categories;
        }

        public void Initialize()
        {
            _collections.didOpenBeatmapLevelCollectionsEvent += OnGridOpened;
            _collections.didCloseBeatmapLevelCollectionsEvent += OnGridClosed;
        }

        public void Dispose()
        {
            _collections.didOpenBeatmapLevelCollectionsEvent -= OnGridOpened;
            _collections.didCloseBeatmapLevelCollectionsEvent -= OnGridClosed;
            _openGrid = null;
        }

        private void OnGridOpened()
        {
            var grid = _collections._annotatedBeatmapLevelCollectionsGridView;
            _openGrid = _categories.selectedLevelCategory == SelectLevelCategoryViewController.LevelCategory.CustomSongs
                ? grid._animator._viewportTransform.GetComponent<VRGraphicRaycaster>()
                : null;
        }

        private void OnGridClosed() => _openGrid = null;

        // Selection and pointer exit both request an animated close. Release the grid before
        // the native exit handler runs. Folder changes and system focus loss close immediately.
        [AffinityPatch(typeof(AnnotatedBeatmapLevelCollectionsGridView),
            nameof(AnnotatedBeatmapLevelCollectionsGridView.OnPointerExit))]
        [AffinityPrefix]
        private void OnGridExit(AnnotatedBeatmapLevelCollectionsGridView __instance)
        {
            if (ReferenceEquals(__instance, _collections._annotatedBeatmapLevelCollectionsGridView))
                OnGridClosed();
        }

        [AffinityPatch(typeof(AnnotatedBeatmapLevelCollectionsGridView),
            nameof(AnnotatedBeatmapLevelCollectionsGridView.CloseLevelCollection))]
        [AffinityPrefix]
        private bool AllowClose(AnnotatedBeatmapLevelCollectionsGridView __instance, bool animated) =>
            !animated || _openGrid is null ||
            !ReferenceEquals(__instance, _collections._annotatedBeatmapLevelCollectionsGridView);

        // Beat Saber sorts VR hits by distance before canvas order. Reuse the grid's real hit
        // so the laser, tile selection and pointer exit all follow the same target.
        [AffinityPatch(typeof(BaseInputModule), "FindFirstRaycast")]
        [AffinityPostfix]
        private void PreferOpenGrid(List<RaycastResult> candidates, ref RaycastResult __result)
        {
            if (_openGrid is null || ReferenceEquals(__result.module, _openGrid))
                return;

            if (__result.module is not VRGraphicRaycaster panel || !IsCanvasHit(__result, panel))
                return;

            foreach (var hit in candidates)
            {
                if (!ReferenceEquals(hit.module, _openGrid) || hit.sortingLayer != __result.sortingLayer)
                    continue;

                if (hit.sortingOrder <= __result.sortingOrder || !IsCanvasHit(hit, _openGrid))
                    continue;

                __result = hit;
                return;
            }
        }

        // VRGraphicRaycaster also reports physics hits on objects outside its canvas.
        private static bool IsCanvasHit(in RaycastResult hit, VRGraphicRaycaster canvas) =>
            hit.gameObject != null && hit.gameObject.transform.IsChildOf(canvas.transform);
    }
}
