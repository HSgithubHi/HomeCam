using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;

namespace HomeCam
{
    public partial class MainWindow : Window
    {
        private const double MoveStep = 20;
        private bool _isDragging;
        private Point _dragStartPoint;
        private double _dragStartOffset;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenVideo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Filter = "Video Files|*.mp4;*.avi;*.mov;*.wmv;*.mkv|All Files|*.*"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            VideoPlayer.Source = new Uri(dialog.FileName);
            VideoPlayer.Play();
            CenterVideo();
        }

        private void MoveUp_Click(object sender, RoutedEventArgs e)
        {
            MoveVideo(-MoveStep);
        }

        private void MoveDown_Click(object sender, RoutedEventArgs e)
        {
            MoveVideo(MoveStep);
        }

        private void CenterVideo_Click(object sender, RoutedEventArgs e)
        {
            CenterVideo();
        }

        private void VideoPlayer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _dragStartPoint = e.GetPosition(VideoViewport);
            _dragStartOffset = VideoTransform.Y;
            VideoPlayer.CaptureMouse();
        }

        private void VideoPlayer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            VideoPlayer.ReleaseMouseCapture();
        }

        private void VideoPlayer_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging)
            {
                return;
            }

            Point currentPoint = e.GetPosition(VideoViewport);
            double deltaY = currentPoint.Y - _dragStartPoint.Y;
            SetVideoOffset(_dragStartOffset + deltaY);
        }

        private void MoveVideo(double deltaY)
        {
            SetVideoOffset(VideoTransform.Y + deltaY);
        }

        private void CenterVideo()
        {
            SetVideoOffset(0);
        }

        private void SetVideoOffset(double offsetY)
        {
            double maxOffset = VideoViewport.ActualHeight / 2;
            VideoTransform.Y = Math.Clamp(offsetY, -maxOffset, maxOffset);
        }
    }
}
