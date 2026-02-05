using Sandbox;
using Sandbox.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;


namespace MafiaCity;

public partial class MafiaCityGame : Component
{
	public static MafiaCityGame GameInstance;
	public static readonly string Version = "v1.0 [GameJam]";
	public static TimeSpan Time { get; set; } = new();
	public static TimeSpan GetTime() => Time;
	public static int TimeTickInterval = 100;

	public static CancellationTokenSource CT = new();
	static DateTime startTime = new DateTime( 1945, 1, 1 );

	private static bool _paused = true;
	public static bool paused { get{ return _paused; } set{ 
			if( value )
				GameInstance.Pause();
			else
				GameInstance.Play();

			_paused = value; 
		}
	}
	public static bool silent_paused
	{
		get { return _paused; }
		set { _paused = value; }
	}

	public static int water = 2;
	public static GameData gameData = new GameData();

	public static Vector3 offset = new Vector3( 0, 0, 1000 );
	public static BBox mapLimit = new BBox( new Vector3( 2400, -2440, 1000 ) + offset, new Vector3( -1540, 2440, 8000 ) + offset );
	public static float mapScale = 0.5f;
	
	static int tempDay = 0;
	static bool tempDayTick = false;

	static TimeSpan lastPunishment = default;

	public static CameraComponent Camera => GameInstance._Camera;
	public CameraComponent _Camera;

	//public MafiaCityGame()
	//{
	//	//if ( Game.IsServer )
	//	//	_ = new SandboxHud();

	//	Initialize();
	//}

	protected override void OnStart()
	{
		base.OnStart();

		GameInstance = this;

		_ = Initialize();

		_Camera = GetComponentInChildren<CameraComponent>();
		_Camera.WorldRotation = new Angles( 90, 180, 0 ).ToRotation();
	}
	protected override void OnUpdate()
	{
		base.OnUpdate();

		Mission.CheckStage();
	}

	public static async Task Initialize()
	{
		//if ( Game.IsClient )
		{
			gameData = new();
			await Map.InitializeMap( offset, mapScale );
			BossEntity.InitializeBosses();
			//Timer.Simple( 0.1f, BossEntity.InitializeBosses );
			await PlaceEntity.InitializePlaces();
			//Timer.Simple( 0.1f, async ()=> await PlaceEntity.InitializePlaces() );

			if ( !paused )
				TimeTick(); // starting time
		}
	}

	//public override void ClientJoined( IClient client )
	//{
	//	base.ClientJoined( client );

	//	var pawn = new Pawn();
	//	client.Pawn = pawn;
	//	pawn.Position = new Vector3( 0, 0, 2000f );
	//}

	public static void PauseToggle() {
		if ( paused )
			GameInstance.Play();
		else
			GameInstance.Pause();
	}
	public static void WaterToggle()
	{
		if ( water == 1 )
			Map.mapModel["sea"].Item1.MaterialGroup = "gray";
		else if ( water == 2 )
			Map.mapModel["sea"].Item1.MaterialGroup = "white";
		else if ( water == 3 )
			Map.mapModel["sea"].Item1.MaterialGroup = "black" ;
		else if ( water == 0 )
			Map.mapModel["sea"].Item1.MaterialGroup = "default";

		water = water >= 3 ? 0 : water+1;
	}

	public void Pause()
	{
		if(!paused)
		{
			_paused = true;
			
			if ( !CT.IsCancellationRequested ) { 
				CT.Cancel();
				CT.Dispose();
			}
		}
	}
	public void Play()
	{
		if ( paused )
		{
			_paused = false;
			CT = new();
			TimeTick();
		}
	}
	private static async void TimeTick()
	{
		float realHoursPerGameYear = 3.0f / 10.0f;
		float msPerGameYear = realHoursPerGameYear * 60 * 60 * 1000;
		float gameYearsPerTick = TimeTickInterval / msPerGameYear;
		while ( !CT.IsCancellationRequested )
		{
			await System.Threading.Tasks.Task.Delay( TimeTickInterval, CT.Token );
			Time += TimeSpan.FromDays( 365 * gameYearsPerTick );

			if ( Time.Days != tempDay && !tempDayTick )
			{
				DayTick( startTime + Time );
				tempDay = Time.Days;
				tempDayTick = true;
			}
			else
				if( tempDayTick )
					tempDayTick = false;
		}
	}

	private static void DayTick( DateTime time )
	{
		Mission.CheckDateEvents(time);

		if ( gameData.money + gameData.moneyEarn < gameData.moneyLimit )
			gameData.money += gameData.moneyEarn;
		else
			gameData.money = gameData.moneyLimit;

		if ( gameData.energy + 5 < 100 )
			gameData.energy += 5;
		else
			gameData.energy = 100;

		if ( gameData.political > 0 && Game.Random.Int( 20 ) == 5)
			gameData.political -= 1;

		if( gameData.political < 5 && Game.Random.Int( 50 ) == 5 && gameData.illegal != 0 && lastPunishment < Time )
		{
			var takeMoney = (int)(gameData.money /3f);
			var takeProperty = gameData.illegal/ Game.Random.Int(0, gameData.illegal/3 );
			DialogMenu.CreateDialog( "The Godfather", $"The government has launched an investigation against you and confiscated some of your property because you have lost your political power. Lost: [Money: {takeMoney} $, Property: {takeProperty}]", "Oh No..." );
			gameData.money -= takeMoney;
			gameData.illegal -= takeProperty;
			lastPunishment = Time + TimeSpan.FromDays( 90f );
		}
	}

	public static void AutoSave() => SaveGame( $"AutoSave_{((new DateTime( 1945, 1, 1 ) + MafiaCityGame.GetTime()).ToString( "dd-MM-yyyy" ))}_[{DateTime.Now.ToString( "dd-MM-yyyy HH-mm" )}]");

	public static void FinishGame( bool badEnding = true )
	{
		silent_paused = true;
		GameOver.OpenMenu( badEnding );
	}

	public static void SaveGame(string savename)
	{
		if ( string.IsNullOrEmpty( savename ) )
			return;

		Dictionary<string, Boss> bosses = new();
		foreach ( var boss in BossEntity.bosses )
			bosses.Add( boss.Key, boss.Value.info );

		Dictionary<string, Place> places = new();
		foreach ( var place in PlaceEntity.places )
			places.Add( place.Key, place.Value.info );

		SaveGame save = new() { gameVersion = Version, gameData = gameData, bosses = bosses, place = places, mapinfo = Map.maps, Time = Time, Position = BossEntity.myBoss.WorldPosition, CurrentCity = BossEntity.myBoss.currentCity };

		FileSystem.Data.WriteAllText( $"{savename}_{((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds()}.save" ,JsonSerializer.Serialize( save ));

		if ( LoadMenu.loadmenu is not null && LoadMenu.loadmenu.IsValid() && LoadMenu.loadmenu.loadsList is not null )
			LoadMenu.loadmenu.loadsList.refreshLoadList();

		if ( SaveMenu.savemenu is not null && SaveMenu.savemenu.IsValid() && SaveMenu.savemenu.loadsList is not null )
			SaveMenu.savemenu.loadsList.refreshLoadList();

		Notification.Notify( $"Game Saved! ({savename})" );

	}
	public static bool LoadSave( string savename )
	{
		if ( string.IsNullOrEmpty( savename ) )
			return false;

		SaveGame load = JsonSerializer.Deserialize<SaveGame>( FileSystem.Data.ReadAllText( $"{savename}.save" ));

		gameData = load.gameData;

		foreach ( var boss in load.bosses )
		{
			BossEntity.bosses[boss.Key].info = boss.Value;

			// Post-load settings
			//if( boss.Value.isDead ) { 
				BossEntity.bosses[boss.Key].panel3D.Enabled = !boss.Value.isDead;
				BossEntity.bosses[boss.Key].GameObject.Enabled = !boss.Value.isDead;
			//}

		}

		BossEntity.myBoss.WorldPosition = load.Position;
		BossEntity.myBoss.currentCity = load.CurrentCity;

		foreach ( var place in load.place )
			PlaceEntity.places[place.Key].info = place.Value;

		foreach( var map in load.mapinfo )
		{
			Map.maps[map.Key].boss = map.Value.boss;
			Map.maps[map.Key].population = map.Value.population;
			Map.maps[map.Key].isCaptured = map.Value.isCaptured;
		}
		
		Time = load.Time;

		paused = false;

		MusicManager.StopAll();

		Notification.Notify( $"Game Loaded! ({savename})" );

		return true;
	}

	public static void RemoveSave( string savename )
	{
		if ( string.IsNullOrEmpty( savename ) )
			return;

		FileSystem.Data.DeleteFile( $"{savename}.save");

		if ( LoadMenu.loadmenu is not null && LoadMenu.loadmenu.IsValid() && LoadMenu.loadmenu.loadsList is not null )
			LoadMenu.loadmenu.loadsList.refreshLoadList();

		if ( SaveMenu.savemenu is not null && SaveMenu.savemenu.IsValid() && SaveMenu.savemenu.loadsList is not null )
			SaveMenu.savemenu.loadsList.refreshLoadList();

		if ( MainMenu.Menu is not null && MainMenu.Menu.IsValid() && MainMenu.Menu.loadsList is not null )
			MainMenu.Menu.loadsList.refreshLoadList();

		Notification.Notify( $"Game Save Removed! ({savename})" );
	}

	public static bool CanBuyAnything(string item = "")
	{
		if(gameData.illegal == 0 && item != "illegal")
		{
			Notification.Notify( $"You have to buy a place!" );
			return false;
		}
		return true;
	}

	public static bool CanBuySoldier() => CanBuySoldierCheckMoney() && CanBuySoldierCheckLimit() && CanBuyAnything();
	public static bool CanBuySoldierCheckMoney() => gameData.money - (gameData.soldierPrice / Ratio.soldierBuyAmountRatio) >= 0;
	public static bool CanBuySoldierCheckLimit() => gameData.soldierLimit > gameData.soldier;
	public static void BuySoldier(Panel p)
	{
		if ( CanBuySoldier() )
		{
			gameData.money -= gameData.soldierPrice / Ratio.soldierBuyAmountRatio;
			gameData.soldier += gameData.soldierLimit / Ratio.soldierBuyAmountRatio;

			if ( gameData.soldier > gameData.soldierLimit )
				gameData.soldier = gameData.soldierLimit;

			Timer.Create( $"{p.Id}_button_sound", 0.5f, 1, () =>
			{
				p.PlaySound( "sounds/ui/atyourdisposal.sound" );
			} );
			Notification.Notify( $"You have bought soldier!" );
		}
		else
		{
			Notification.Notify( $"Insufficient Money!" );
		}
	}

	public static bool CanBuyWeapon() => CanBuyWeaponCheckMoney() && CanBuyWeaponCheckLimit() && CanBuyAnything();
	public static bool CanBuyWeaponCheckMoney() => gameData.money - gameData.weaponPrice / Ratio.weaponBuyAmountRatio >= 0;
	public static bool CanBuyWeaponCheckLimit() => gameData.weaponLimit > gameData.weapon;

	public static void BuyWeapon( Panel p )
	{
		if ( CanBuyWeapon() )
		{
			gameData.money -= gameData.weaponPrice / Ratio.weaponBuyAmountRatio;
			gameData.weapon += gameData.weaponLimit / Ratio.weaponBuyAmountRatio;

			if ( gameData.weapon > gameData.weaponLimit )
				gameData.weapon = gameData.weaponLimit;

			Timer.Create( $"{p.Id}_button_sound", 0.5f, 1, () =>
			{
				if ( p != null && p.IsValid() )
					p.PlaySound( "sounds/ui/reload.sound" );
			} );
			
			Notification.Notify( $"You have bought Weapon !" );
		}
		else
		{
			Notification.Notify( $"Insufficient Money!" );
		}
	}

	public static bool CanBuyIllegal() => CanBuyIllegalCheckMoney() && CanBuyIllegalCheckLimit() && CanBuyAnything("illegal");
	public static bool CanBuyIllegalCheckMoney() => gameData.money - gameData.illegalPrice / Ratio.illegalBuyAmountRatio >= 0;
	public static bool CanBuyIllegalCheckLimit() => gameData.illegalLimit > gameData.illegal;

	public static void BuyIllegal( Panel p )
	{
		if ( CanBuyIllegal() )
		{
			gameData.money -= gameData.illegalPrice / Ratio.illegalBuyAmountRatio;
			gameData.illegal += gameData.illegalLimit / Ratio.illegalBuyAmountRatio;

			if ( gameData.illegal > gameData.illegalLimit )
				gameData.illegal = gameData.illegalLimit;

			Notification.Notify( $"You have bought Place !" );
		}
		else
		{
			Notification.Notify( $"Insufficient Money!" );
		}
	}

	public static bool CanBuyPolitical() => CanBuyPoliticalCheckMoney() && CanBuyPoliticalCheckLimit() && CanBuyAnything();
	public static bool CanBuyPoliticalCheckMoney() => gameData.money - gameData.politicalPrice >= 0;
	public static bool CanBuyPoliticalCheckLimit() => 100 > gameData.political;

	public static void BuyPolitical( Panel p )
	{
		if ( CanBuyPolitical() )
		{
			gameData.money -= gameData.politicalPrice;

			if ( gameData.political + 5 > 100 )
				gameData.political = 100;
			else
				gameData.political += 5;

			Timer.Create( $"{p.Id}_button_sound", 0.5f, 1, () =>
			{
				p.PlaySound( "sounds/ui/nooneshouldhearthis.sound" );
			} );

			Notification.Notify( $"You have given bribe!" );
		}
		else
		{
			Notification.Notify( $"Insufficient Money!" );
		}
	}

	public static bool CanTakeEnergy( int energy ) => gameData.energy - energy >= 0;

	public static void TakeEnergy(int energy)
	{
		if( CanTakeEnergy( energy ) )
			gameData.energy -= energy;
	}

	public static int TakeSoldierRandomly()
	{
		var random = Game.Random.Int( 1, (int)(gameData.soldierLimit * Game.Random.Float(0.1f,0.35f) ) );
		if ( gameData.soldier - random >= 0 )
		{
			gameData.soldier -= random;
			return random;

		}
		else
		{
			var diff = random - gameData.soldier;
			gameData.soldier = 0;
			return diff;
		}
	}
	
	public static void KillBoss(string cityName)
	{
		BossEntity.bosses[cityName].info.isDead = true;
		BossEntity.bosses[cityName].panel3D.Enabled = false;
		BossEntity.bosses[cityName].GameObject.Enabled = false;
		Map.maps[BossEntity.myBoss.currentCity].isCaptured = true;

		Mission.UpdateStage();
	}

	public static bool AnyCityPlacesNotCaptured(string city) => PlaceEntity.places.Where(x=>x.Value.info.mapName == city).Where(x=>!x.Value.info.isCaptured).Any();

	public static void AddHistory(string str) => gameData.history = $"[{((new DateTime( 1945, 1, 1 ) + MafiaCityGame.GetTime()).ToString( "dd/MM/yyyy" ))}] {str}\n{gameData.history}";
}

public static class Ratio
{
	public static int difficulty = 1;
	public static int moneyLimitRatio = 5000000 * (difficulty);
	public static int moneyEarnRatio = 100 * (difficulty);
	public static int soldierLimitRatio = 1 * (difficulty);
	public static int soldierPriceRatio = 2400 * (difficulty);
	public static int soldierBuyAmountRatio = 3;
	public static int weaponLimitRatio = 36 * (difficulty);
	public static int weaponPriceRatio = 35000 * (difficulty);
	public static int weaponBuyAmountRatio = 8;
	public static int illegalLimitRatio = 10 * (difficulty);
	public static int illegalPriceRatio = 10000 * (difficulty);
	public static int illegalBuyAmountRatio = 1;
	public static int politicalPriceRatio = 125 * (difficulty);
}

[Serializable]
public class SaveGame
{
	public string gameVersion { get; set; } = MafiaCityGame.Version;
	public GameData gameData { get; set; }
	public Dictionary<string, Boss> bosses { get; set; }
	public Dictionary<string, Place> place { get; set; }
	public Dictionary<string, MapInfo> mapinfo { get; set; }
	public TimeSpan Time { get; set; }
	public Vector3 Position { get; set; }
	public string CurrentCity { get; set; }
}

[Serializable]
public class GameData
{
	public int money { get; set; } = 7500;
	public int moneyLimit => Mission.GetLevel() * Ratio.moneyLimitRatio;
	public int moneyEarn => (int)(illegal * MathF.Exp( Mission.GetLevel() * 0.25f ) * Ratio.moneyEarnRatio * ((political / 400f)));
	public int power => Math.Min((int)((((float)money/moneyLimit) * 100 * 0.2f) + (((float)weapon / weaponLimit) * 100) * 0.4f + (((float)soldier/ soldierLimit) * 100 ) * 0.15f + (political *0.25f)),100);
	public int soldier { get; set; } = 0;
	public int soldierLimit => (int)MathF.Pow(Mission.GetLevel(),2f) * Ratio.soldierLimitRatio;
	public int soldierPrice => Mission.GetLevel() * Ratio.soldierPriceRatio;
	public int weapon { get; set; } = 0;
	public int weaponLimit => Mission.GetLevel() * Ratio.weaponLimitRatio;
	public int weaponPrice => Mission.GetLevel() * Ratio.weaponPriceRatio;
	public int illegal { get; set; } = 0;
	public int illegalLimit => Mission.GetLevel() * Ratio.illegalLimitRatio;
	public int illegalPrice => Mission.GetLevel() * Ratio.illegalPriceRatio;
	public int date { get; set; } = 0; // not necessary
	public int political { get; set; } = 26; //0-100 percent
	public int politicalPrice => (int)MathF.Exp( Mission.GetLevel() ) * Ratio.politicalPriceRatio;
	public int energy { get; set; } = 100; //0-100 percent
	public int gameOver { get; set; } = 0; // 0 = not over, 1 = good ending, 2 = bad ending
	public int stage { get; set; } = 0;
	public int level { get; set; } = 1;
	public string history { get; set; } = $"Game Started [{DateTime.Now.ToString("dd/MM/yyyy HH:mm")}]\n";
}

[Serializable]
public class Boss
{
	public string name { get; set; }
	public int power { get; set; }
	public bool isDead { get; set; }
}

[Serializable]
public class Place
{
	public bool isCaptured { get; set; }
	public string mapName { get; set; }
}

[Serializable]
public class MapInfo
{
	public Boss boss { get; set; }
	public int population { get; set; }
	public bool isCaptured { get; set; }
	public (string, string, Vector3) bspInfo { get; set; }
}
