using Sandbox;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace MafiaCity
{
	public partial class BossEntity : Component
	{
		public static BossEntity myBoss;

		public static Dictionary<string, BossEntity> bosses = new();

		public Boss info = default;
		public Boss3DPanel panel3D = default;
		public string currentCity = "syracuse"; // only for our boss
		public Status currentStatus = Status.Idling;
		public Vector3? targetPos;
		public Vector3 tempTargetPos = Vector3.Zero;
		public string targetCity;
		float timeDeltaTemp = 1f;

		public enum Status
		{
			Idling,
			Walking,
			InWar
		}

		public struct bossStaticInfo
		{
			public string map { get; set; }
			public Vector3 pos { get; set; }
			public Rotation rot{ get; set; }
			public string prefab { get; set; }
			public int power { get; set; }
			public string image { get; set; }
			public string aka { get; set; }
			public string story { get; set; }
			public int stage { get; set; }
		}

		public static Dictionary<string, bossStaticInfo> bossInfo = new Dictionary<string, bossStaticInfo>()
		{
			{ "Terry Corleone", new(){ stage = 0, aka = "Terry Corleone", map ="syracuse",pos = new Vector3(961, 1897 ,0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab", power = 10 ,image ="/materials/ui/Bosses/terry.png", story="The undisputed leader of the organization." }}, //us
			{ "The Godfather", new(){ stage = 0, aka = "The Godfather", map ="syracuse", pos = new Vector3(961, 1897 ,0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab", power = 10 ,image ="/materials/ui/Bosses/boss_template.png", story="The undisputed leader of the organization." } }, //our boss, passive
			{ "Francesco Martini", new(){ stage = 3,  aka = "Francesco “The Frank” Martini", map ="ragusa", pos = new Vector3(1225, 1128, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab", power = 15 ,image ="/materials/ui/Bosses/francesco.png", story="Describes a ranking made member of a family who leads a crew of soldiers. A capo is similar to a military captain who commands soldiers." } },
			{ "Leonardo Martini", new(){ stage = 4, aka = "Leonardo “The Leo” Martini",  map ="messina", pos = new Vector3(-1287, 2166, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab", power = 20,image ="/materials/ui/Bosses/leonardo.png" , story="Describes a ranking made member of a family who leads a crew of soldiers. A capo is similar to a military captain who commands soldiers." } },
			{ "Riccardo Martini", new(){ stage = 5,  aka = "Riccardo “The Rick” Martini", map ="catania", pos = new Vector3(-403, 1487, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab", power = 30,image ="/materials/ui/Bosses/riccardo.png" , story="Describes a ranking made member of a family who leads a crew of soldiers. A capo is similar to a military captain who commands soldiers." } },
			{ "Alessio Martini", new(){ stage = 6, aka = "Alessio “The Alex” Martini",  map ="enna", pos = new Vector3(408, 419, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab" , power = 40,image ="/materials/ui/Bosses/alessio.png", story="Describes a ranking made member of a family who leads a crew of soldiers. A capo is similar to a military captain who commands soldiers." } },
			{ "Fabio Martini", new(){ stage = 7, aka = "Fabio “The Fab” Martini", map ="caltanissetta", pos = new Vector3(173, -44, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab" , power = 50,image ="/materials/ui/Bosses/fabio.png", story="Describes a ranking made member of a family who leads a crew of soldiers. A capo is similar to a military captain who commands soldiers." } },
			{ "Marco Martini", new(){ stage = 8, aka = "Marco “The Mark” Martini",  map ="agrigento", pos = new Vector3(246, -792, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab" , power = 65,image ="/materials/ui/Bosses/marco.png", story="A counselor and adviser to the boss. The consigliere is a trusted friend and confidant, usually the Number 3 man in the family." } },
			{ "Andrea Martini", new(){ stage = 9, aka = "Andrea “The Andy” Martini",  map ="palermo", pos = new Vector3(-895, -1329, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab" , power = 85,image ="/materials/ui/Bosses/andrea.png", story="A powerful second in command, the underboss could be a family member, such as a son who is being groomed to one day take over the family business." } },
			{ "Emanuele Martini", new(){ stage = 10, aka = "Emanuele “The Boss” Martini",  map ="trapani", pos = new Vector3(-585, -2111, 0), rot = Rotation.From(new Angles()), prefab="models/mafia_terry_1.prefab" , power = 100,image ="/materials/ui/Bosses/emanuele.png", story="The undisputed leader of the organization." } },// enemy boss
		};

		protected override void OnStart()
		{
			base.OnStart();
			GameObject.Tags.Add( "boss" );
		}

		public static void InitializeBosses()
		{
			foreach ( var boss in bosses )
				if( boss.Value  != null && boss.Value.IsValid())
					boss.Value.Destroy();

			bosses.Clear();

			foreach ( var boss in bossInfo )
			{
				if ( boss.Key == "The Godfather" )
					continue;

				//if (  )
				//{
					GameObject _go = new GameObject();
					_go.Parent = Map.mapModel[boss.Value.map].Item1.GameObject;

					BossEntity bossEntity = _go.AddComponent<BossEntity>();
					bossEntity.currentCity = boss.Value.map;
					bossEntity.WorldPosition = boss.Value.pos + MafiaCityGame.offset;
					bossEntity.WorldRotation = Rotation.From( new Angles( 0, Game.Random.Int( 0, 360 ), 0 ) );//boss.Value.rot;
					bossEntity.info = new() { power = boss.Value.power , name = boss.Key };

				GameObject _go2 = new GameObject();
				_go2.Parent = _go;
				_go2.WorldPosition += new Vector3( 0, 200, 50 );

				var wp = _go2.AddComponent<WorldPanel>();
				wp.LookAtCamera = true;
				wp.RenderScale = 3f;

				//var ro = wp.RenderOptions;
				//ro.AfterUI = true;

				wp.PanelSize = new Vector2( 8000, 9000 );

					Map.maps[boss.Value.map].boss = bossEntity.info;

					if ( boss.Value.map == "syracuse" )
						myBoss = _go.GetComponent<BossEntity>();

					var go = GameObject.Clone( boss.Value.prefab, new CloneConfig { StartEnabled = true } );
					go.Parent = bossEntity.GameObject;
					go.WorldPosition = bossEntity.WorldPosition;
					go.WorldRotation = bossEntity.WorldRotation;//Rotation.LookAt( tr.Normal );
					go.WorldScale = 5f;
					
					bosses.Add( boss.Key, bossEntity );

					//bossEntity.panel3D = new Boss3DPanel( go, boss.Key, boss.Value.power, boss.Value.map == "syracuse" );
				var boss3dpanel = _go2.AddComponent<Boss3DPanel>();

				boss3dpanel.ent = go;
				boss3dpanel.name = boss.Key;
				boss3dpanel.power = boss.Value.power;
				boss3dpanel.ourboss = boss.Value.map == "syracuse";
				boss3dpanel.image = BossEntity.bossInfo[boss.Key].image;
				if ( boss.Value.map == "syracuse" )
				{
					boss3dpanel.namebgcolor = "333333";
					boss3dpanel.namefontcolor = "d4d4d4";

				}

				bossEntity.panel3D = boss3dpanel;

				//}
			}
		}
		public void GotoCity(string city)
		{
			if( currentStatus == Status.Idling )
			{
				currentStatus = Status.Walking;
				targetPos = bossInfo.Where(x=>x.Value.map == city ).FirstOrDefault().Value.pos + MafiaCityGame.offset +(Vector3.Random * new Vector3(250f,250f,0f));
				targetCity = city;
				MusicManager.dialogsound = Sound.Play( $"sounds/vo/walk{Game.Random.Int(1,5)}.sound" );
			}
			else
				Notification.Notify( "You are busy, can not move..", "warning" );
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();

			if ( currentStatus == Status.Walking && targetPos is not null)
			{
				var dist = targetPos?.Distance( WorldPosition );
				if ( targetPos?.Distance( WorldPosition ) < 50f)
				{
					targetPos = null;
					currentStatus = Status.Idling;
					myBoss.currentCity = targetCity;
					timeDeltaTemp = 1;
					Notification.Notify( $"Welcome To {(targetCity?.Length > 0 ? char.ToUpperInvariant( targetCity[0] ) + targetCity[1..] : targetCity)}!" );
				}
				else
				{
					timeDeltaTemp += Time.Delta;
					if( timeDeltaTemp > 0.9f )
					{
						var energyConsumed = (int)MathX.Remap( dist.Value, 0, 1000, 1, 10 );
						if ( MafiaCityGame.gameData.energy - energyConsumed > 0 )
						{
							MafiaCityGame.gameData.energy -= energyConsumed;

							Vector3 direction = targetPos.Value - WorldPosition;
							tempTargetPos = WorldPosition + (direction * 30f * Time.Delta);
							timeDeltaTemp = 0;

							var substracted = (tempTargetPos - WorldPosition).WithZ( 0 ).EulerAngles;
							substracted.pitch /= 10;
							WorldRotation = substracted.ToRotation();
						}
					}
					WorldPosition = WorldPosition.LerpTo( targetPos.Value, Time.Delta );//tempTargetPos
				}
			}
		}
	}
}
