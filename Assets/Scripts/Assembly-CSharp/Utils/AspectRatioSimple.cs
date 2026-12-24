using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utils
{
    [ExecuteAlways, RequireComponent(typeof(RectTransform))]
    public sealed class AspectRatioSimple : UIBehaviour, ILayoutElement, ILayoutSelfController
    {
        public enum AspectMode { None, WidthControlsHeight, HeightControlsWidth }

        [SerializeField] private AspectMode _aspectMode;
        [SerializeField, Min(0.001f)] private float _aspectRatio = 1f;
        [SerializeField] private int _layoutPriority = 1;

        private DrivenRectTransformTracker tracker;
        private RectTransform Rect => (RectTransform)transform;
        private float Ratio => Mathf.Max(0.001f, _aspectRatio);

        public AspectMode m_aspectMode { get => _aspectMode; set { if (_aspectMode != value) { _aspectMode = value; SetDirty(); } } }
        public float m_aspectRatio { get => _aspectRatio; set { if (!Mathf.Approximately(_aspectRatio, value)) { _aspectRatio = value; SetDirty(); } } }

        public float minWidth => -1f;
        public float minHeight => -1f;
        public float preferredWidth => _aspectMode == AspectMode.HeightControlsWidth ? Rect.rect.height * Ratio : -1f;
        public float preferredHeight => _aspectMode == AspectMode.WidthControlsHeight ? Rect.rect.width / Ratio : -1f;
        public float flexibleWidth => -1f;
        public float flexibleHeight => -1f;
        public int layoutPriority => _layoutPriority;

        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }

        public void SetLayoutHorizontal()
        {
            tracker.Clear();
            if (_aspectMode == AspectMode.HeightControlsWidth)
                Fit(RectTransform.Axis.Horizontal, preferredWidth, DrivenTransformProperties.SizeDeltaX);
        }

        public void SetLayoutVertical()
        {
            if (_aspectMode == AspectMode.WidthControlsHeight)
                Fit(RectTransform.Axis.Vertical, preferredHeight, DrivenTransformProperties.SizeDeltaY);
        }

        private void Fit(RectTransform.Axis axis, float size, DrivenTransformProperties property)
        {
            tracker.Add(this, Rect, property);
            if (!Mathf.Approximately(Rect.rect.size[(int)axis], size))
                Rect.SetSizeWithCurrentAnchors(axis, size);
        }

        protected override void OnEnable() { base.OnEnable(); SetDirty(); }
        protected override void OnDisable() { tracker.Clear(); SetDirty(); base.OnDisable(); }
        protected override void OnTransformParentChanged() { base.OnTransformParentChanged(); SetDirty(); }
        protected override void OnDidApplyAnimationProperties() { SetDirty(); }
        protected override void OnRectTransformDimensionsChange() { SetDirty(); }
#if UNITY_EDITOR
        protected override void OnValidate() { base.OnValidate(); SetDirty(); }
#endif
        private void SetDirty()
        {
            if (!CanvasUpdateRegistry.IsRebuildingLayout()) LayoutRebuilder.MarkLayoutForRebuild(Rect);
        }
    }
}
