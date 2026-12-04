using Godot;

public partial class Enemy : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 60f;
	Player _player;
	NavigationAgent2D _pathfinding;
	Timer _timer;
	Timer _endChase;
	Marker2D _startPos;
	RayCast2D _rayCast;
	
	private bool _followPlayer;
	private bool _goBack;
	
	public override void _Ready()
	{
		Area2D area = GetNode<Area2D>("Sight");
		_player = GetNode<Player>(	"/root/Game/Player");
		_pathfinding = GetNode<NavigationAgent2D>("PathFinding");
		_timer = GetNode<Timer>("Timer");
		_endChase = GetNode<Timer>("EndChase");
		_startPos = GetNode<Marker2D>("/root/Game/StartPos");
		area.BodyEntered += OnBodyEntered;
		area.BodyExited += OnBodyExited;
		_timer.Timeout += OnTimerTimeout;
		_endChase.Timeout += OnChaseTimerTimeout;
		_rayCast = GetNode<RayCast2D>("LOS");
	}

	public override void _PhysicsProcess(double delta)
	{
		/* if(_player == null) return;
		{
			_rayCast.TargetPosition = _rayCast.ToLocal(_player.GlobalPosition);
			_rayCast.ForceRaycastUpdate();
		}

		//GD.Print(_rayCast.GetCollider());
		*/
		//if(_rayCast.GetCollider() is Player || _goBack)
		if(_followPlayer || _goBack)
		{
			Vector2 direction = (_pathfinding.GetNextPathPosition() - GlobalPosition).Normalized();
            
			if (!_pathfinding.IsTargetReached())
			{
				Velocity = direction * Speed; 
				MoveAndSlide();
			}
		}

		else
		{
			_endChase.Start();
		}

		if (_pathfinding.IsNavigationFinished())
		{
			Velocity = Vector2.Zero;
		}
	}
	
	private void MakePath()
	{
		if(_rayCast.GetCollider() is Player)
		{
			_pathfinding.TargetPosition = _player.GlobalPosition;
		}
		
		else if(_goBack)
		{
			_pathfinding.TargetPosition = _startPos.GlobalPosition;
		}
	}
	
	private void OnBodyEntered(Node2D body)
	{
		if (body is Player)
		{
			_followPlayer = true;
		}
	}
	
	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_endChase.Start();
			_rayCast.TargetPosition = _rayCast.ToLocal(_startPos.GlobalPosition);
			_rayCast.ForceRaycastUpdate();
		}
	} 
	
	private void OnTimerTimeout()
	{
		MakePath();
	}
	
	private void OnChaseTimerTimeout()
	{
		_goBack =  true;
	}
}