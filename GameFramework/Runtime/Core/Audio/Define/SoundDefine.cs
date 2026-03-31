namespace GameFramework.Core
{
	public static class SoundDefine
	{
		public static readonly string soundMusicVolume = "Music_Volume";
		public static readonly string soundVoiceVolume = "Voice_Volume";
		public static readonly string soundSoundVolume = "Sound_Volume";
		public static readonly string soundMediaVolume = "Media_Volume";
		public static readonly string soundLocale = "Sound_Locale";
		// Audio Mixer Group名称
		public static readonly string GROUP_MASTER = "Master";
		public static readonly string GROUP_MUSIC = "Music";
		public static readonly string GROUP_VOC = "VOC";
		public static readonly string GROUP_SFX = "SFX";
		public static readonly string GROUP_UI = "UI";
		public static readonly string GROUP_AMB = "AMB";
		public static readonly string GROUP_TIMELINE = "TIMELINE";
		public static readonly string GROUP_HIT = "HIT";
		public static readonly string GROUP_SKILL = "SKILL";

		// Audio Mixer Group Exposed Parameters
		public static readonly string VOLUME_OF_SFX = "SFXVolume";
		public static readonly string VOLUME_OF_MUSIC = "MusicVolume";
		public static readonly string VOLUME_OF_VOICE = "VoiceVolume";
		public static readonly string VOLUME_OF_MEDIA = "MediaVolume";
		public static readonly string VOLUME_OF_MASTER = "MasterVolume";

		//  Table Id Offset
		public static readonly int MUSIC_START_ID = 1;
		public static readonly int SFX_START_ID = 1000001;
		public static readonly int VOICE_START_ID = 2000001;
		public static readonly int MEDIA_START_ID = 3000001;
		public static readonly int TYPE_MAX_AMOUNT = 1000000;
	}
}