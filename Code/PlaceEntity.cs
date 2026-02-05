using Sandbox;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MafiaCity
{
	public partial class PlaceEntity : Component
	{
		public static Dictionary<string, PlaceEntity> places = new();

		public Place info = default;
		public string placeName;
		SkinnedModelRenderer model;
		public struct placeStaticInfo
		{
			public string map { get; set; }
			public Vector3 pos { get; set; }
			public Rotation rot { get; set; }
			public string prefab { get; set; }
			public string image { get; set; }
			public int power { get; set; }
			public (string, string, Vector3) bspInfo { get; set; }

		}

		public static Dictionary<string, placeStaticInfo> placeInfo = new Dictionary<string, placeStaticInfo>()
		{
			{ "GodFather's Castle", new(){ map ="syracuse",pos = new Vector3(1543, 1701 ,0), rot = Rotation.From(new Angles()), power = 10, prefab="models/place_1.prefab", image ="/materials/ui/Places/fathersCastle.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_mansion_novi.bsp", Vector3.Zero)} },
			{ "Old Mansion", new(){ map ="messina", pos = new Vector3(-770, 735, 0), rot = Rotation.From(new Angles()),power = 15, prefab="models/place_1.prefab", image ="/materials/ui/Places/smallville.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_oldmansion.bsp", new Vector3(-899,171,177)) } },
			{ "Historical Mansion", new(){ map ="catania", pos = new Vector3(785, 894, 0), rot = Rotation.From(new Angles()), power = 25, prefab="models/place_1.prefab", image ="/materials/ui/Places/mansion1.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_mansion2000.bsp", new Vector3(9,351,184)) } },
			{ "72th Street", new(){ map ="ragusa", pos = new Vector3(1593, 1439, 0), rot = Rotation.From(new Angles()),power = 10, prefab="models/place_1.prefab" , image ="/materials/ui/Places/mansion2.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_72th_street.bsp", Vector3.Zero)} },
			{ "Enna Place", new(){ map ="enna", pos = new Vector3(-320, 644, 0), rot = Rotation.From(new Angles()),power = 35 , prefab="models/place_1.prefab", image ="/materials/ui/Places/ennaplace.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "de_france.bsp",new Vector3(756,-246,-19)) } },
			{ "Mansion Enna", new(){ map ="enna", pos = new Vector3(169, 567, 0), rot = Rotation.From(new Angles()), power = 35, prefab="models/place_1.prefab" , image ="/materials/ui/Places/mansion3.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_mansion_summer.bsp", new Vector3(1375,-34,-299))} },
			{ "Factory", new(){ map ="caltanissetta", pos = new Vector3(1030,  565, 0), rot = Rotation.From(new Angles()), power = 45, prefab="models/place_1.prefab", image ="/materials/ui/Places/mansion4.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_jungle_assault.bsp", Vector3.Zero) } },
			{ "Hotel", new(){ map ="palermo", pos = new Vector3(-463, -69, 0), rot = Rotation.From(new Angles()), power = 80, prefab="models/place_1.prefab" , image ="/materials/ui/Places/hotel.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_nmhotel.bsp", new Vector3(-436,1650,-429))} },
			{ "Wide Coast", new(){ map ="palermo", pos = new Vector3(-226, -1238, 0), rot = Rotation.From(new Angles()), power = 80, prefab="models/place_1.prefab" , image ="/materials/ui/Places/widecoast.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "as_coast.bsp", new Vector3(-1041,2445,1038))} },
			{ "Palm", new(){ map ="agrigento", pos = new Vector3(835, -185, 0), rot = Rotation.From(new Angles()),  power = 60, prefab="models/place_1.prefab", image ="/materials/ui/Places/palm.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_palm.bsp", Vector3.Zero) } },
			{ "Coast", new(){ map ="agrigento", pos = new Vector3(67, -1578, 0), rot = Rotation.From(new Angles()), power = 60, prefab="models/place_1.prefab", image ="/materials/ui/Places/city1.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "de_mon.bsp", new Vector3(2138,-1482,709)) } },
			{ "Palace", new(){ map ="trapani", pos = new Vector3(-54, -2101, 20), rot = Rotation.From(new Angles()), power = 100, prefab="models/place_1.prefab", image ="/materials/ui/Places/city2.png" ,bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_bikini.bsp", Vector3.Zero) } },
		};

		public PlaceEntity() {

			//SetupPhysicsFromSphere( PhysicsMotionType.Static, Vector3.Zero, 100f );
			
		}

		protected override void OnStart()
		{
			base.OnStart();
			GameObject.Tags.Add( "place" );

		}
		public static async Task InitializePlaces()
		{
			foreach ( var place in places )
				if ( place.Value != null && place.Value.IsValid() )
					place.Value.Destroy();

			places.Clear();

			foreach ( var place in placeInfo )
			{
				//if ( PrefabLibrary.TrySpawn<Entity>( place.Value.prefab, out var spawnEntity ) )
				//{

				GameObject _go = new GameObject();
				_go.Parent = Map.mapModel[place.Value.map].Item1.GameObject;
				_go.WorldScale = 1f;

				PlaceEntity placeEntity = _go.AddComponent<PlaceEntity>();
				placeEntity.placeName = place.Key;
				placeEntity.WorldPosition = place.Value.pos + MafiaCityGame.offset;
				placeEntity.WorldRotation = Rotation.From( new Angles( 0, Game.Random.Int( 0, 360 ), 0 ) );//place.Value.rot;
				placeEntity.model = _go.AddComponent<SkinnedModelRenderer>();
				placeEntity.model.Model = await ResourceLibrary.LoadAsync<Model>( "models/places.vmdl" );
				var collider = _go.AddComponent<BoxCollider>();
				collider.Scale = new Vector3(26,28,50);

				GameObject _go2 = new GameObject();
				_go2.Parent = _go;
				_go2.WorldPosition += new Vector3( 0, 200, 50 );

				var wp = _go2.AddComponent<WorldPanel>();
				wp.LookAtCamera = true;
				wp.RenderScale = 0.45f;
				wp.PanelSize = new Vector2( 8000, 9000 );

				var ro = wp.RenderOptions;
				ro.Overlay = true;

				placeEntity.info = new() { mapName = place.Value.map };
					if ( place.Key == "GodFather's Castle" )
						placeEntity.info.isCaptured = true;

					/*spawnEntity.Parent = placeEntity;
					spawnEntity.Position = placeEntity.Position;
					spawnEntity.Rotation = placeEntity.Rotation;*/

					places.Add( place.Key, placeEntity );


				var place3dpanel = _go2.AddComponent<Place3DPanel>();

				place3dpanel.ent = placeEntity.GameObject;
				place3dpanel.name = place.Key;
				place3dpanel.image = PlaceEntity.placeInfo[place.Key].image;
				
				//}
			}


		}
	}
}
