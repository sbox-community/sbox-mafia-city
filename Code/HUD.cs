using MapParser;
using Sandbox;
using Sandbox;
using Sandbox.UI;
using Sandbox.Utility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static Sandbox.PhysicsGroupDescription.BodyPart;

namespace MafiaCity;

public partial class HUD : PanelComponent
{
	static GameObject hoveringMap = default;
	static GameObject hoveringMapEntity = default;
	static List<MapHoverInfo> MapHovers = new();
	public static TopBar topBar = default;
	public static LeftBar leftBar = default;
	public static RightBar rigthBar = default;
	public static OnMouseWheelPanel onMouseWheelPanel = default;
	public static Panel? pausedInfo;
	public bool mainMenuEnabled = true;
	

	static Material hoverMaterial = default;
	/*static Material hoverMaterialFriend = default;
	static Material hoverMaterialEnemy = default;*/
	public struct MapHoverInfo
	{
		public GameObject map;
		public SkinnedModelRenderer mapModel;
		public string mapName;
		public GameObject mapText;
		public float percentage;
		public Vector3 basePosition;
		public Vector3 targetPosition;
	}
	protected override void OnStart()
	{
		MainMenu.Menu = null;
		FirstGameStarting.Menu = null;

		Panel.Style.Position = PositionMode.Absolute;
		Panel.Style.PointerEvents = PointerEvents.All;
		Panel.Style.Width = Length.Fraction( 1f );
		Panel.Style.Height = Length.Fraction( 1f );

		topBar = Panel.AddChild<TopBar>();
		leftBar = Panel.AddChild<LeftBar>();
		rigthBar = Panel.AddChild<RightBar>();
		onMouseWheelPanel = Panel.AddChild<OnMouseWheelPanel>();
		
		Panel.AddEventListener( "onclick", OnClick );
	}

	public static void InitializeMapHovers()
	{

		foreach ( var ent in Game.ActiveScene.GetAllObjects( true ) )
		{
			if ( ent.Tags.Has( "map" ) && ent.IsRoot )
			{
				var entName = ent.Tags.FirstOrDefault( x => x.Contains( "name" ) ).Replace( "name", "" );
				var hover = new MapHoverInfo()
				{
					map = ent,
					mapModel = ent.GetComponent<SkinnedModelRenderer>(),
					mapName = entName,
					mapText = Game.ActiveScene.GetComponentsInChildren<SkinnedModelRenderer>().FirstOrDefault( x => x.Tags.Has( "maptext" ) && x.Tags.Has( $"name{entName}" ) ).GameObject,
					percentage = 0f,
					basePosition = ent.WorldPosition,
					targetPosition = ent.WorldPosition + (Vector3.Up * 10)
				};
				MapHovers.Add( hover );
			}
		}

		hoverMaterial = Material.Create( "hoverMaterial.vmat", "simple" );
		hoverMaterial.Set( "g_vColorTint", Color.Red );
		hoverMaterial.Set( "g_flMetalness", 1.0f );
		hoverMaterial.Set( "Color", Texture.White );
		hoverMaterial.Set( "Rougness", Texture.White );
		hoverMaterial.Set( "Normal", Texture.Transparent );

		/*hoverMaterialFriend = Material.Create( "hoverMaterialFriend", "friendzone" );
		hoverMaterialFriend.Set( "g_vColorTint", Color.Red );
		hoverMaterialFriend.Set( "g_flMetalness", 1.0f );
		hoverMaterialFriend.Set( "Color", Texture.White );
		hoverMaterialFriend.Set( "Rougness", Texture.White );
		hoverMaterialFriend.Set( "Normal", Texture.Transparent );
		hoverMaterialEnemy = Material.Create( "hoverMaterialEnemy", "enemyzone" );
		hoverMaterialEnemy.Set( "g_vColorTint", Color.Red );
		hoverMaterialEnemy.Set( "g_flMetalness", 1.0f );
		hoverMaterialEnemy.Set( "Color", Texture.White );
		hoverMaterialEnemy.Set( "Rougness", Texture.White );
		hoverMaterialEnemy.Set( "Normal", Texture.Transparent );*/
	}

	public static bool IsAnyMenuActive() => FirstGameStarting.Menu != null || MafiaStuffMenu.Menu != null || DirtyBusinessMenu.Menu != null  || MissionHistory.Menu != null || MissionMenu.Menu != null || WarMenu.Menu != null || CityMapMenu.Menu != null || DialogMenu.Menu != null || MafiaCityGame.paused;

	public static GameObject TraceMouse( CameraComponent Camera )
	{
		var r = Camera.ScreenPixelToRay( Mouse.Position );
		var p = r.Project( 10000f );
		var tr = Game.ActiveScene.Trace.Ray( r.Position, p )
		.Radius(100f)
		.Run();

		//Line line = new Line( r.Position , p);
		//Game.ActiveScene.DebugOverlay.Line( line,Color.Red, 0.5f );
		//Log.Info( r.Position + "       --------------        " + p );
		//Log.Info( tr.GameObject );
		return tr.GameObject;
	}

	public void HoverMapTick()
	{

		if ( IsAnyMenuActive() )
			return;

		for(var i = 0; i < MapHovers.Count; i++)
		{
			var map = MapHovers[i];
			map.percentage = map.percentage.LerpTo( hoveringMap == map.map ? 1f : 0f,  0.5f );
			map.map.WorldPosition = Vector3.Lerp(map.basePosition,map.targetPosition,map.percentage);
			map.map.WorldScale = hoveringMap == map.map ? MafiaCityGame.mapScale * 1.01f: MafiaCityGame.mapScale;
			map.mapText.WorldPosition = map.map.WorldPosition;
			Map.ChangeMapMaterial( map.mapModel, hoveringMap == map.map ? hoverMaterial : Map.mapMaterials[map.mapName].Item1 ); //(Map.maps[map.mapName].isCaptured ? hoverMaterialFriend : hoverMaterialEnemy)

			MapHovers[i] = map;
		}

		var mapEnt = TraceMouse( MafiaCityGame.Camera);

		if ( mapEnt != null && mapEnt.Tags.Has( "map" ) )
			hoveringMap = mapEnt;
		else
			hoveringMap = default;


		if ( mapEnt != null && (mapEnt.Tags.Has( "boss" ) || mapEnt.Tags.Has( "place" )) )
		{
			if ( hoveringMapEntity != null )
			{
				hoveringMapEntity.WorldScale = hoveringMapEntity.Tags.Has( "boss" ) ? 5f : 1f;
				Map.ChangeMapMaterial( hoveringMapEntity.GetComponent<SkinnedModelRenderer>(), null );
			}

			hoveringMapEntity = mapEnt;

			hoveringMapEntity.WorldScale = hoveringMapEntity.Tags.Has( "boss" ) ? 7f : 1.5f;
			Map.ChangeMapMaterial( hoveringMapEntity.GetComponent<SkinnedModelRenderer>(), hoverMaterial );
		}
		else
		{
			if( hoveringMapEntity!= null)
			{
				hoveringMapEntity.WorldScale = hoveringMapEntity.Tags.Has( "boss" ) ? 5f : 1f;
				Map.ChangeMapMaterial( hoveringMapEntity.GetComponent<SkinnedModelRenderer>(), null );
			}

			hoveringMapEntity = default;
		}

	}
	public void OnClick(PanelEvent e)
	{
		if ( IsAnyMenuActive() )
			return;

		//if(e.Button = "leftclick")
		//if( e.Target == Panel )
		openLeftBar( hoveringMap );

		if ( hoveringMapEntity != null  )
		{
			if ( hoveringMapEntity.Tags.Has( "boss" ) )
			{
				if ( BossEntity.myBoss.currentCity != hoveringMapEntity.Parent.GetComponent<BossEntity>().currentCity )
					Notification.Notify( "Firstly, you must go to the city!", "warning" );
				else if ( hoveringMapEntity.Parent.GetComponent<BossEntity>().info.name != BossEntity.myBoss.info.name && !hoveringMapEntity.Parent.GetComponent<BossEntity>().info.isDead )
					DialogMenu.CreateDialog( hoveringMapEntity.Parent.GetComponent<BossEntity>().info.name, BossDialog.randomDialog( BossDialog.bossDialogs["passiveDialogs"] ), "...", "", true );

			}
			else if ( hoveringMapEntity.Tags.Has( "place" ) )
			{
				if ( BossEntity.myBoss.currentCity != PlaceEntity.placeInfo[hoveringMapEntity.GetComponent<PlaceEntity>().placeName].map )
					Notification.Notify( "Firstly, you must go to the city!", "warning" );
				else
					if ( hoveringMapEntity.GetComponent<PlaceEntity>().info.isCaptured )
						CityMapMenu.OpenMenu( hoveringMapEntity.GetComponent<PlaceEntity>().placeName, PlaceEntity.placeInfo[hoveringMapEntity.GetComponent<PlaceEntity>().placeName].bspInfo.Item1, PlaceEntity.placeInfo[hoveringMapEntity.GetComponent<PlaceEntity>().placeName].bspInfo.Item2, PlaceEntity.placeInfo[hoveringMapEntity.GetComponent<PlaceEntity>().placeName].bspInfo.Item3 );
					else
						//if ( Map.maps[hoveringMapEntity.GetComponent<PlaceEntity>().info.mapName].boss.name == BossEntity.bosses.Last().Key && Mission.GetStage() != 10 )
						//	Notification.Notify( "You have to down all of the mafia members before attack to this boss!", "warning" );
						//else
							WarMenu.OpenMenu( hoveringMapEntity.GetComponent<PlaceEntity>().placeName, PlaceEntity.placeInfo[hoveringMapEntity.GetComponent<PlaceEntity>().placeName].image, true, hoveringMapEntity.GetComponent<PlaceEntity>().info.isCaptured );
			}
		}
	}
	
	void IsPaused()
	{
		if(MafiaCityGame.paused || MafiaCityGame.CT.IsCancellationRequested )
		{
			if( pausedInfo is null)
			{
				pausedInfo = Panel.AddChild<Panel>();
				pausedInfo.Style.Width = Length.Fraction( 1f );
				pausedInfo.Style.Height = Length.Fraction( 1f );
				pausedInfo.Style.Position = PositionMode.Absolute;
				pausedInfo.Style.ZIndex = -20;
				pausedInfo.Style.Set( "backdrop-filter:saturate(0%);align-items:center;" );

				var pausedLabel = pausedInfo.AddChild<Label>();
				pausedLabel.Style.Width = Length.Fraction( 1f );
				pausedLabel.Style.Height = Length.Fraction( 1f );
				pausedLabel.Style.Left = Length.Fraction( 0.445f );
				pausedLabel.Style.Top= Length.Fraction( 0.1f );
				pausedLabel.Style.Margin = Length.Pixels( 20f );
				pausedLabel.Style.FontSize = 64f;
				pausedLabel.Style.FontFamily = "corleone";
				pausedLabel.Text = "Game Paused!";
				pausedLabel.Style.Set( "text-shadow: 0px 0px 3px rgba( black, 1 ),0px 0px 1px rgba( white, 1 );" );

			}
		}
		else
		{
			if ( pausedInfo is not null )
			{
				pausedInfo.Delete();
				pausedInfo = null;
			}
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();

		HoverMapTick();
		IsPaused();

		if ( mainMenuEnabled )
		{
			MainMenu.OpenMenu();
			mainMenuEnabled = false;
			MusicManager.StopAll();
		}

	}

	public static void openLeftBar( GameObject ent )
	{
		if( ent != null )
		{
			var mapName = ent.Tags.FirstOrDefault( x => x.Contains( "name" ) ).Replace( "name", "" );
			
			if(!leftBar.IsValid())
				leftBar = Game.ActiveScene.GetComponentInChildren<HUD>().Panel.AddChild<LeftBar>();
			leftBar.OpenMenu();
			leftBar.UpdateInfo( mapName );
		}
		else
		{
			leftBar.CloseMenu();			
			// close menu
		}
	}

	public static void CloseOtherMenus( Type type )
	{
		if ( type != typeof( MafiaStuffMenu ) && MafiaStuffMenu.Menu is not null )
			MafiaStuffMenu.Menu.CloseMenu();

		else if ( type != typeof( DirtyBusinessMenu ) && DirtyBusinessMenu.Menu is not null )
			DirtyBusinessMenu.Menu.CloseMenu();

		else if ( type != typeof( MissionMenu ) && MissionMenu.Menu is not null )
			MissionMenu.Menu.CloseMenu();

		else if ( type != typeof( MissionHistory ) && MissionHistory.Menu is not null )
			MissionHistory.Menu.CloseMenu();

	}
	public static void MainMenuEnable(bool enable = true)
	{
		Game.ActiveScene.GetComponentInChildren<HUD>().mainMenuEnabled = enable;
	}

	//Disabled
	public static Color StringToColor( string str, int seed = 4 )
	{
		// Convert string to hash code
		//int hashCode = str.FastHash() * seed;

		// Generate random color using hash code
		/*Random rand = new Random( hashCode );
		byte r = (byte)rand.Next( 0, 256 );
		byte g = (byte)rand.Next( 0, 256 );
		byte b = (byte)rand.Next( 0, 256 );*/

		// Return the color
		return new Color( 0.85f, 0.85f, 0.85f, 1 );//Color.FromBytes( r, g, b, 255 ).Lighten( 1 ); 
	}
}
