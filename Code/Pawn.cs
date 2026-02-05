using Sandbox;
using Sandbox.Diagnostics;
using System;
using System.Linq;

namespace MafiaCity;

partial class MafiaPlayer : Component
{
	public Vector3 InputDirection { get; protected set; }
	public static float MouseWheel { get; set; }
	//public bool Freeze { get; set; }

	//public override void BuildInput()
	//{
	//	if ( MapViewer.renderglobalpanel is not null )
	//	{
	//		Freeze = true;
	//		return;
	//	}

	//	Freeze = false;
	//	InputDirection = Input.AnalogMove;

	//	/*var look = Input.AnalogLook;

	//	var viewAngles = ViewAngles;
	//	viewAngles += look;
	//	ViewAngles = viewAngles.Normal;*/
	//}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if ( Input.EscapePressed )
		{
			MiniMainMenu.OpenMenu();
			Input.EscapePressed = false;
		}
	}
	protected override void OnFixedUpdate() {

		base.OnFixedUpdate();

		if ( MapViewer.renderglobalpanel is not null )
			return;

		//if ( Input.MouseWheel.y != 0f )
		//	MouseWheel = Input.MouseWheel.y * -1f;

		//InputDirection = Input.AnalogMove;


		//if ( Freeze )
		//	return;

		//Rotation = ViewAngles.ToRotation();

		// build movement from the input values
		//var movement = InputDirection.Normal;

		// rotate it to the direction we're facing
		//Velocity = Rotation * movement;

		// apply some speed to it
		//Velocity *= Input.Down( InputButton.Run ) ? 1000 : 200;

		float scale = Input.Down( "run" ) ? 20 : 10;


		MafiaCityGame.Camera.WorldPosition += Input.Down( "backward" ) ? Vector3.Forward * scale : 0;
		MafiaCityGame.Camera.WorldPosition += Input.Down( "forward" ) ? Vector3.Backward * scale : 0;
		MafiaCityGame.Camera.WorldPosition += Input.Down( "right" ) ? Vector3.Left * scale : 0;
		MafiaCityGame.Camera.WorldPosition += Input.Down( "left" ) ? Vector3.Right * scale : 0;

		MafiaCityGame.Camera.WorldPosition += Vector3.Up * (scale * 15f) * MouseWheel;
		MouseWheel = MouseWheel.LerpTo( 0, 0.1f );

		// apply it to our position using MoveHelper, which handles collision
		// detection and sliding across surfaces for us
		//MoveHelper helper = new MoveHelper( Position, Velocity );
		//helper.Trace = helper.Trace.Size( 16 );
		//if ( helper.TryMove( Time.Delta ) > 0 )
		//{
		//	Position = helper.Position;
		//}

		// may expensive?
		if ( !MafiaCityGame.mapLimit.Overlaps( BBox.FromPositionAndSize( MafiaCityGame.Camera.WorldPosition, 1f ) ) )
		{
			MafiaCityGame.Camera.WorldPosition = MafiaCityGame.mapLimit.ClosestPoint( MafiaCityGame.Camera.WorldPosition );
			//Velocity = 0;
		}
		else
			//Rotation here because when pushing the limit with mouse wheel, Camera is shaking
			MafiaCityGame.Camera.WorldRotation = new Angles( 90 - MathX.Remap( MafiaCityGame.Camera.WorldPosition.z, MafiaCityGame.mapLimit.Mins.z, MafiaCityGame.mapLimit.Maxs.z, 0f, 15f ), 180, 0 ).ToRotation();

		// If we're running serverside and Attack1 was just pressed, spawn a ragdoll
		/*if ( Game.IsServer && Input.Pressed( InputButton.PrimaryAttack ) )
		{
			var ragdoll = new ModelEntity();
			ragdoll.SetModel( "models/citizen/citizen.vmdl" );
			ragdoll.Position = Position + Rotation.Forward * 40;
			ragdoll.Rotation = Rotation.LookAt( Vector3.Random.Normal );
			ragdoll.SetupPhysicsFromModel( PhysicsMotionType.Dynamic, false );
			ragdoll.PhysicsGroup.Velocity = Rotation.Forward * 1000;
		}*/
	}

	///// <summary>
	///// Called every frame on the client
	///// </summary>
	//public override void FrameSimulate( IClient cl )
	//{
	//	base.FrameSimulate( cl );

	//	// Update rotation every frame, to keep things smooth
	//	//Rotation = ViewAngles.ToRotation();

	//	Camera.Position = Position;
	//	//Camera.Rotation = Rotation;

	//	// Set field of view to whatever the user chose in options
	//	Camera.FieldOfView = Screen.CreateVerticalFieldOfView( Game.Preferences.FieldOfView );

	//	// Set the first person viewer to this, so it won't render our model
	//	Camera.FirstPersonViewer = this;
	//}
}
