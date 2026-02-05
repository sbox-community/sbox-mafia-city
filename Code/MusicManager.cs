using Sandbox;

namespace MafiaCity
{
	public class MusicManager : Component
	{
		public static SoundHandle dialogsound = default;
		public static SoundHandle notifysound = default;

		static SoundHandle skyAmbient = default;
		static SoundHandle earthAmbient = default;
		static SoundHandle mainmusic = default;
		static SoundHandle actionmusic = default;

		static bool actionMusicEnabled = false;
		
		static float mainmusicvolume = 0f;
		static float mainmusicvolumeLimit = 0.05f;
		static float actionmusicvolume = 0f;
		static float actionmusicvolumeLimit = 0.1f;

		protected override void OnUpdate()
		{
			base.OnUpdate();
			
			//if ( Game.IsClient )
			{
				var diff = MafiaCityGame.Camera.WorldPosition.z - MafiaCityGame.offset.z;

				if ( MainMenu.Menu == null ) { 
					if ( skyAmbient == null || !skyAmbient.IsPlaying )
						skyAmbient = Sound.Play( "sounds/sky/ambient.sound" );

					skyAmbient.Volume = diff < 4000 ? 0f : diff.Remap(1000f,8000f,0f,0.1f);

					if ( earthAmbient == null || !earthAmbient.IsPlaying )
						earthAmbient = Sound.Play( "sounds/sky/birds.sound" );

					earthAmbient.Volume = diff > 3000 ? 0f : diff.Remap( 1000f, 8000f, 0.01f, 0f );
				}

				if ( mainmusic == null || !mainmusic.IsPlaying )
					mainmusic = Sound.Play( $"sounds/music/{(MainMenu.Menu is not null && MainMenu.Menu.IsValid() ? "mainmenu": "main")}.sound");

				if ( actionMusicEnabled )
				{
					if ( actionmusicvolume < actionmusicvolumeLimit )
						actionmusicvolume += Time.Delta / 10f;
					if ( mainmusicvolume > 0f )
						mainmusicvolume -= Time.Delta / 10f;
					else
						mainmusicvolume = 0f;

					if ( actionmusic != null && !actionmusic.IsPlaying )
						actionMusicEnabled = false;
				}
				else
				{
					if ( mainmusicvolume < mainmusicvolumeLimit )
						mainmusicvolume += Time.Delta/10f;
					if ( actionmusicvolume > 0f )
						actionmusicvolume -= Time.Delta/10f;
					else
						actionmusicvolume = 0f;
				}

				if( actionmusic != null)
					actionmusic.Volume =  actionmusicvolume;
				if( mainmusic != null)
					mainmusic.Volume = mainmusicvolume;
			}
		}

		public static void SwitchActionMusic( string actmusic, float volume = 0f, float volumeLimit = 0.1f )
		{
			if( actionmusic != null && actionmusic.IsPlaying )
				actionmusic.Stop();

			actionmusic = Sound.Play( $"sounds/music/{actmusic}.sound" );
			if ( volume != 0f )
				actionmusic.Volume = volume;
			actionMusicEnabled = true;
			actionmusicvolumeLimit = volumeLimit;
		}

		public static void SwitchMainMusic() => actionMusicEnabled = false;

		public static void StopAll()
		{
			if( notifysound.IsValid())
				notifysound.Stop();
			if ( mainmusic.IsValid() )
				mainmusic.Stop();
			if ( actionmusic.IsValid() )
				actionmusic.Stop();
			if ( skyAmbient.IsValid() )
				skyAmbient.Stop();
			if ( earthAmbient.IsValid() )
				earthAmbient.Stop();
			if ( dialogsound.IsValid() )
				dialogsound.Stop();
		}
	}
}
