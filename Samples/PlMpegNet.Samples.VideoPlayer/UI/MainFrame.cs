using Microsoft.Xna.Framework.Content;
using Myra.Graphics2D.UI;
using PlMpegNet.Samples.VideoPlayer.MonoGame;
using PlMpegNet.Samples.VideoPlayer.MonoGame.UI;

namespace PlMpegNet.Samples.VideoPlayer.UI
{
	public partial class MainFrame
	{
		public VideoPlayerWidget VideoPlayer;

		public float PositionInSeconds
		{
			get => VideoPlayer.PositionInSeconds;

			set
			{
				if (value.EpsilonEquals(VideoPlayer.PositionInSeconds))
				{
					return;
				}

				VideoPlayer.PositionInSeconds = value;
				UpdateTimeLabel();

				var sliderPos = VideoPlayer.PositionInSeconds / VideoPlayer.DurationInSeconds;
				_sliderTime.Value = sliderPos;
			}
		}

		public MainFrame()
		{
			BuildUI();

			VideoPlayer = new VideoPlayerWidget
			{
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};

			_panelVideo.Widgets.Add(VideoPlayer);

			_sliderVolume.ValueChanged += (s, a) => VideoPlayer.Volume = _sliderVolume.Value;
		}

		public void LoadVideo(string path, ContentManager content)
		{
			VideoPlayer.Load(path, content);
			UpdateTimeLabel();
		}

		private void UpdateTimeLabel()
		{
			_labelTime.Text = VideoPlayer.PositionInSeconds.FormatTimeInSeconds() + "/" + VideoPlayer.DurationInSeconds.FormatTimeInSeconds();
		}
	}
}