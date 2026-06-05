using Android.Content;
using Android.Util;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenCaptureMB
{
    public class CameraOverlayView : FrameLayout, global::Android.Views.View.IOnTouchListener
    {
        private float _lastX;
        private float _lastY;
        //private readonly VisioForge.Core.UI.Android.VideoViewGL _videoView;
        private readonly VisioForge.Core.UI.Android.VideoView _videoView;

        public CameraOverlayView(Context context) : base(context)
        {
            SetBackgroundColor(global::Android.Graphics.Color.Red);

            var marginDp = 30;
            var marginPx = ConvertDpToPx(marginDp, context);
            var layoutParams = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.WrapContent,
                ViewGroup.LayoutParams.WrapContent);
            layoutParams.SetMargins(marginPx, marginPx, marginPx, marginPx);

            //_videoView = new VisioForge.Core.UI.Android.VideoViewGL(context);
            _videoView = new VisioForge.Core.UI.Android.VideoView(context);
            _videoView.LayoutParameters = layoutParams;
            AddView(_videoView);

            //var view = new global::Android.Views.View(context);
            //view.SetBackgroundColor(global::Android.Graphics.Color.Yellow);
            //view.LayoutParameters = layoutParams;
            //AddView(view);

            SetOnTouchListener(this);
        }

        public VisioForge.Core.Types.IVideoView VideoView => _videoView;

        public bool OnTouch(global::Android.Views.View? v, MotionEvent? e)
        {
            switch (e?.Action)
            {
                case MotionEventActions.Down:
                    _lastX = e.RawX;
                    _lastY = e.RawY;
                    return true;
                case MotionEventActions.Move:
                    System.Diagnostics.Debug.WriteLine($"Touch move: {e.RawX}/{_lastX}, {e.RawY}/{_lastY}");

                    var deltaX = e.RawX - _lastX;
                    var deltaY = e.RawY - _lastY;
                    var layoutParams = (WindowManagerLayoutParams)LayoutParameters!;
                    layoutParams.X += (int)deltaX;
                    layoutParams.Y += (int)deltaY;
                    var windowManager = (IWindowManager)Context!.GetSystemService(global::Android.Content.Context.WindowService)!;
                    windowManager.UpdateViewLayout(this, layoutParams);
                    _lastX = e.RawX;
                    _lastY = e.RawY;
                    return true;
            }
            return false;
        }

        private static int ConvertDpToPx(float dp, Context context)
        {
            return (int)TypedValue.ApplyDimension(
                ComplexUnitType.Dip,
                dp,
                context.Resources.DisplayMetrics);
        }
    }
}
