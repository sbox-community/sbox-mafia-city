using Sandbox;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MafiaCity
{
	public static class Map
	{
		// <Map Name, Map, Map Text>
		public static Dictionary<string, MapInfo> maps = new();
		public static Dictionary<string, (SkinnedModelRenderer, SkinnedModelRenderer)> mapModel = new();
		public static Dictionary<string, (Material, Material)> mapMaterials = new();

		public static async Task InitializeMap(Vector3 pos, float scale) {

			foreach ( var _map in mapModel )
			{
				if ( _map.Value.Item1 != null && _map.Value.Item1.IsValid() )
					_map.Value.Item1.GameObject.Destroy();

				if ( _map.Value.Item2 != null && _map.Value.Item2.IsValid() )
					_map.Value.Item2.GameObject.Destroy();
			}

			maps.Clear();
			mapModel.Clear();
			mapMaterials.Clear();

			GameObject mapgo;
			SkinnedModelRenderer map;
			SkinnedModelRenderer mapText;
			string mapName;
			string mapPath = "models/map/";

			mapName = "sea";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.WorldPosition = pos;
			//mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			map.WorldScale = scale;
			mapModel.Add( mapName, (map, null) );
			map.MaterialGroup = "gray";
			

			mapName = "borders";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.WorldPosition = pos;
			//mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			ChangeColorOfMap( map, Color.Gray );
			map.WorldScale = scale;
			mapModel.Add( mapName, (map, null) );

			mapName = "agrigento";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse("#A5C15D").Value), ChangeColorOfMap( mapText, Color.Black )));
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 155000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_italy_downtown.bsp", new Vector3(447,-227,-231)) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "caltanissetta";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#FFB261" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 25000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_city_assault.bsp", Vector3.Zero) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "catania";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#B496CB" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 5000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "de_sienna_cz.bsp", new Vector3(10, 228, 134)) } ); //de_smalltown_maniak
			mapgo.AddComponent<ModelCollider>();

			mapName = "enna";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#8FB6D9" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 35750, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "cs_italy_winter.bsp", new Vector3(124,2281,173)) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "messina";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#F8C300" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 35000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "de_ankara_cf.bsp", new Vector3(-1133,-248,126)) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "palermo";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>($"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#80D2BB" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 300000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "de_chaves_city.bsp", Vector3.Zero) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "ragusa";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>($"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#E4DB5E" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 10000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "big_city2.bsp", Vector3.Zero) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "syracuse";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#89C7B6" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 2500, isCaptured = true, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "big_city.bsp", new Vector3(126, 309, 721)) } );
			mapgo.AddComponent<ModelCollider>();

			mapName = "trapani";
			mapgo = Game.ActiveScene.CreateObject();
			map = mapgo.AddComponent<SkinnedModelRenderer>();
			map.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}.vmdl" );
			map.Tags.Add( "map" );
			map.Tags.Add( $"name{mapName}" );
			map.WorldPosition = pos;
			mapText = mapgo.AddComponent<SkinnedModelRenderer>();
			mapText.Model = await ResourceLibrary.LoadAsync<Model>( $"{mapPath}{mapName}_text.vmdl" );
			mapText.WorldPosition = pos;
			mapText.Tags.Add( "maptext" );
			mapText.Tags.Add( $"name{mapName}" );
			mapModel.Add( mapName, (map, mapText) );
			mapMaterials.Add( mapName, (ChangeColorOfMap( map, Color.Parse( "#BC8A99" ).Value ), ChangeColorOfMap( mapText, Color.Black )) );
			map.WorldScale = scale;
			mapText.WorldScale = scale;
			maps.Add( mapName, new() { population = 25000, bspInfo = ("http://www.half-life.fr/cs/mapsmirror/", "Big_City_alpha.bsp", Vector3.Zero) } );
			mapgo.AddComponent<ModelCollider>();

			HUD.InitializeMapHovers();
		}

		static Material ChangeColorOfMap(SkinnedModelRenderer map, Color color)
		{
			Material m = Material.Create( $"{map}_{Game.Random.Int( 0, int.MaxValue - 1 )}.vmat", "simple" );
			m.Set( "g_vColorTint", color );
			m.Set( "g_flMetalness", 1.0f );
			m.Set( "Color", Texture.White );
			m.Set( "Rougness", Texture.White );
			m.Set( "Normal", Texture.Transparent );

			map.MaterialOverride = m;
			return m;
		}

		public static void ChangeMapMaterial( SkinnedModelRenderer ent, Material mat)
		{
			if( ent != null && ent.IsValid() )
			{
				ent.ClearMaterialOverrides();
				ent.MaterialOverride =mat;
			}
		}
	}
}
