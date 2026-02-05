using Sandbox;
using System;
using System.Collections.Generic;

namespace MafiaCity
{
	public static class Mission
	{

		public static int GetStage() => MafiaCityGame.gameData.stage;
		public static int GetLevel() => MafiaCityGame.gameData.level;

		public static void SetStage( int newStage )
		{
			MafiaCityGame.gameData.stage = newStage;
		}
		static void SetLevel( int newLevel )
		{
			//TODO: level up sound
			MafiaCityGame.gameData.level = newLevel;
		}

		//stage, message list
		public static Dictionary<int, List<string>> theFathersMissions = new();

		public static void UpdateStage( int newstage = 0 )
		{
			SetStage( newstage != 0 ? newstage : GetStage() + 1 );

			if ( GetStage() == 0 )
			{
				//DialogMenu.CreateDialog( "The Godfather", "Welcome to the family, my nephew. Your first duty is to work hard and save some money. Then you can buy yourself a place. (To do that, click on the money icon on the bottom right and earn some cash, then click on the hat icon and say buy a place.)", "Okay Don!", "1", false, true, true );
			}
			else if ( GetStage() == 1 )
			{
				SetLevel( GetLevel() + 1 );
				MusicManager.SwitchActionMusic( "hit1", 0.5f );
				DialogMenu.CreateDialog( "The Godfather", "Good job, son. Now find some new family members for our family. (To do that, click on the hat icon on the right and say recruit soldiers.)", "Right away Don!", "2", false, true, true );
				Sandbox.Services.Achievements.Unlock( "new_start" );
			}
			else if ( GetStage() == 2 )
			{
				MusicManager.SwitchActionMusic( "hit2", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Good job, son. Get to know the new family members who joined us. They will take a bullet for you.", "Thank you Don!", "3", false, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Now, son, the Thompsons have been the symbols of our family for centuries. That’s why I want you to buy some new weapons for our family..", "Of course Don!", "4", false, true, true );
				Sandbox.Services.Achievements.Unlock( "recruit_fam_mem" );
			}

			else if ( GetStage() == 3 )
			{
				MusicManager.SwitchActionMusic( "hit3", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Congratulations, son. With these weapons in our hands, I don’t know any enemy who can stand in our way...", "My Don!", "5", false, true, true );
				DialogMenu.CreateDialog( "Francesco Martini", "I heard you got some new guns, who are you gonna use them for, huh?", "Who are you?", "f1", true, true, true );
				DialogMenu.CreateDialog( "Francesco Martini", "I’m your real father.", "Get outta here", "f2", true, true, true );
				DialogMenu.CreateDialog( "Francesco Martini", "See you soon kid...", "...", "f3", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Son! Son! Do you see those bastards ?", "I see Don..", "6", false, true, true );
				DialogMenu.CreateDialog( "The Godfather", "It’s time to go to war, son. Go and get stronger and take out anyone who threatens our family.", "Of course Don!", "7", false, true, true );
				Sandbox.Services.Achievements.Unlock( "thompsons" );
			}

			else if ( GetStage() == 4 )
			{
				MusicManager.SwitchActionMusic( "hit4", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Congratulations, son, but this is just the beginning..", "Who's next don!", "8", false, true, true );
				DialogMenu.CreateDialog( "Leonardo Martini", "You! you… you killed my brother...", "It will be your turn", "r1", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "The next job is this bastard, son", "I'm going over!", "9", false, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_frank" );
			}
			else if ( GetStage() == 5 )
			{
				MusicManager.SwitchActionMusic( "hit5", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Good job, son, you choose the next one..", "Thank you Don!", "10", false, true, true );
				DialogMenu.CreateDialog( "Riccardo Martini", "I don’t know who’s behind you, but he won’t save you either", "It's your turn wait I'm coming", "r2", true, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_leo" );
			}
			else if ( GetStage() == 6 )
			{
				MusicManager.SwitchActionMusic( "hit6", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Son, I see a light in you, you can do this job..", "I'm at your service Don!", "11", false, true, true );
				DialogMenu.CreateDialog( "Alessio Martini", "Killing Riccardo was good, I would have done it if you didn’t..", "You bastard!", "r3", true, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_rick" );
			}
			else if ( GetStage() == 7 )
			{
				MusicManager.SwitchActionMusic( "hit7", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Son, it wasn’t hard for you..", "I kill that bastard Don!", "12", false, true, true );
				DialogMenu.CreateDialog( "Fabio Martini", "An opportunity to prove myself to the boss, I’ll bury you soon..", "Wait I'm coming for you", "r4", true, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_alex" );
			}
			else if ( GetStage() == 8 )
			{
				MusicManager.SwitchActionMusic( "hit8", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Good job, son, you killed all of Emanuele’s soldiers, next is The Mark bastard..", "Died Know Don!", "13", false, true, true );
				DialogMenu.CreateDialog( "Marco Martini", "Your work is very impressive, we can agree on a common point..", "In the Grave!", "r5", true, true, true );
				DialogMenu.CreateDialog( "Emanuele Martini", "I see a rising star, a young man whose name I just heard. I want to give you a chance, come and kiss my hand, swear loyalty and be my soldier. I am your real father.", "I already have a father, The Godfather!", "m1", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Be more careful from now on, son. These bastards will use the power of the state to come after you.", "Got it Don!", "14", false, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_fab" );
			}
			else if ( GetStage() == 9 )
			{
				MusicManager.SwitchActionMusic( "hit9", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Good job, son. You killed Emanuele’s most important man. There’s only one left, the scumbag named The Andy, whole country is afraid of this scumbag’s power. Teach them such a lesson, kid..", "Died Know Don!", "15", false, true, true );
				DialogMenu.CreateDialog( "Andrea Martini", "You idiot, I’ll feed your bones to the dogs so that no fool will ever die like a fool like you.", "Talk to My Thompson!", "r6", true, true, true );
				DialogMenu.CreateDialog( "Emanuele Martini", "You managed to piss me off. You’re a dead man now!", "Daddy told you it's not your turn..", "m2", true, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_mark" );
			}
			else if ( GetStage() == 10 )
			{
				MusicManager.SwitchActionMusic( "hit10", 0.5f );
				SetLevel( GetLevel() + 1 );
				DialogMenu.CreateDialog( "The Godfather", "Your final mission, son. Go and get our REVENGE..", "I'm coming Emanue I'm coming..", "16", false, true, true );
				DialogMenu.CreateDialog( "Emanuele Martini", "I’LL KILL YOU!!! I’LL KILL YOU!!!", "Wait i'm coming for you!", "m3", true, true, true );
				Sandbox.Services.Achievements.Unlock( "kill_andy" );
			}
			else if ( GetStage() == 11 )
			{
				MusicManager.SwitchActionMusic( "end", 0.3f );
				MafiaCityGame.FinishGame(false);
				Sandbox.Services.Achievements.Unlock( "kill_boss" );
				return;
			}
			MafiaCityGame.AutoSave();
		}

		public static void CheckStage()
		{
			if ( GetStage() == 0 )
				if ( MafiaCityGame.gameData.illegal != 0 )
					UpdateStage();

			if ( GetStage() == 1 )
				if ( MafiaCityGame.gameData.soldier == MafiaCityGame.gameData.soldierLimit )
					UpdateStage();

			if ( GetStage() == 2 )
				if ( MafiaCityGame.gameData.weapon > 11 )
					UpdateStage();

			/*if ( GetStage() == 1 )
				if ( MafiaCityGame.gameData.weapon > 100 )
					UpdateStage( 2 );*/

		}


		public static void CheckDateEvents( DateTime time )
		{
			if ( time >= new DateTime( 1955, 1, 1 ) )
			{
				MusicManager.SwitchActionMusic( "badend",0.3f );
				MafiaCityGame.FinishGame(true);
			}
			else if ( time == new DateTime( 1950, 1, 1 ) )
			{
				MusicManager.SwitchActionMusic( "hit1", 0.5f );
				DialogMenu.CreateDialog( "The Godfather", "Son, I’ve come halfway, this cancer is killing me, I don’t have much time left..", "Almost there, Don.", "17", false, true, true );
			}
			else if ( time == new DateTime( 1951, 1, 1 ) )
			{
				MusicManager.SwitchActionMusic( "hit1", 0.5f );
				DialogMenu.CreateDialog( "Emanuele Martini", "Did you like it..", "What do you mean!", "m4", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Son, Emanuele bastard raided one of our places, we lost a lot of men..", "Bastard!", "18", false, true, true );

				MafiaCityGame.gameData.soldier /= 2;
				MafiaCityGame.AutoSave();
			}
			else if ( time == new DateTime( 1952, 1, 1 ) )
			{
				MusicManager.SwitchActionMusic( "hit1", 0.5f );
				DialogMenu.CreateDialog( "Emanuele Martini", "The state may have launched an investigation against you.", "What do you mean!", "m5", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Son, Emanuele bastard seized all our money through the state..", " Impossible!", "19", false, true, true );

				MafiaCityGame.gameData.money = 0;
				MafiaCityGame.AutoSave();
			}
			else if ( time == new DateTime( 1953, 1, 1 ) )
			{
				MusicManager.SwitchActionMusic( "hit1", 0.5f );
				DialogMenu.CreateDialog( "Emanuele Martini", "It was easy..", "What do you mean!", "m6", true, true, true );
				DialogMenu.CreateDialog( "The Godfather", "Son, Emanuele bastard set a trap for us and killed our brothers..", "Noooooo!", "20", false, true, true );

				MafiaCityGame.gameData.soldier /= 2;
				MafiaCityGame.AutoSave();
			}
		}
	}

	public static class StageBriefInfo
	{
		public static Dictionary<int, string> info = new()
		{
			{0, "Save money and buy a place"},
			{1, "Bring new family members"},
			{2, "Buy Thompsons aka the Lord of the weapons!"},
			{3, "Get strong and kill The Frank bastard!"},
			{4, "Get strong and kill The Leo bastard!"},
			{5, "Get strong and kill The Rick bastard!"},
			{6, "Get strong and kill The Alex bastard!"},
			{7, "Get strong and kill The Fab bastard!"},
			{8, "Get strong and kill The Mark bastard!"},
			{9, "Get strong and kill The Andy bastard!"},
			{10, "Get strong and finish off the Martini family! Kill Emanuele “The Boss” Martini!"},
			{11, "Finished!"},
		};
	}


	public static class BossDialog
	{
		public static Dictionary<string, List<string>> bossDialogs = new()
		{
			{ "passiveDialogs", new(){
				"How dare you come and talk to me, or do you want to die?",
				"Who do you think you are to talk to me like that, do you have a death wish?",
				"What gives you the nerve to come and face me, do you want to die?",
				"How dare you speak to me in that manner, are you looking for trouble?",
				"By what right do you confront me, do you crave an early grave?",
				"What makes you so bold to challenge me, do you seek your doom?",
				"Who are you to address me in such a way, do you wish to end your life?",
				"How do you have the audacity to stand up to me, do you long for death?",
				"On what grounds do you oppose me, do you desire to perish?",
				"What’s your excuse for talking back to me, are you asking for death?",
			} }
		};		
		public static string randomDialog(List<string> list) => list[ Game.Random.Int( 0, list.Count-1 ) ];
	}

}
