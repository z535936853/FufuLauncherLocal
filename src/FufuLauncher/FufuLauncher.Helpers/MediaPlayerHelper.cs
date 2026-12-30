using System;
using Windows.Media.Playback;

namespace FufuLauncher.Helpers;

public static class MediaPlayerHelper
{
	public static MediaPlayer CreateLoopingMutedPlayer()
	{
		MediaPlayer obj = new MediaPlayer
		{
			IsLoopingEnabled = true,
			IsMuted = true
		};
		DisableSystemMediaControls(obj);
		return obj;
	}

	public static void DisableSystemMediaControls(MediaPlayer? mediaPlayer)
	{
		if (mediaPlayer == null)
		{
			return;
		}
		try
		{
			mediaPlayer.CommandManager.IsEnabled = false;
		}
		catch (Exception)
		{
		}
	}
}
