using Godot;

public partial class Enemy : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 60f;
	Player _player;
	NavigationAgent2D _pathfinding;
	Timer _timer;
	Timer _stopfollow;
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
		_stopfollow = GetNode<Timer>("StopFollow");
		_startPos = GetNode<Marker2D>("/root/Game/StartPos");
		_rayCast = GetNode<RayCast2D>("LOS");
		area.BodyEntered += OnBodyEntered;
		area.BodyExited += OnBodyExited;
		_timer.Timeout += OnTimerTimeout;
		_stopfollow.Timeout += OnChaseTimerTimeout;
	}

	public override void _PhysicsProcess(double delta)
	{

		if (_rayCast.GetCollider() is not Player)
		{
			_stopfollow.Start();
			_rayCast.TargetPosition = _rayCast.ToLocal(_player.GlobalPosition);

		}
		
		if(_followPlayer || _goBack) 
		{
			Vector2 direction = (_pathfinding.GetNextPathPosition() - GlobalPosition).Normalized();
            
			if (!_pathfinding.IsTargetReached())
			{
				Velocity = direction * Speed; 
				MoveAndSlide();
			}
		}

		if (_pathfinding.IsNavigationFinished())
		{
			Velocity = Vector2.Zero;
		}
	}
	
	private void MakePath()
	{
		if(_followPlayer)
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
		if (body is Player && _rayCast.GetCollider() is Player)
		{
			_followPlayer = true;
			_rayCast.TargetPosition = _rayCast.ToLocal(_player.GlobalPosition);
			_rayCast.ForceRaycastUpdate();
			_stopfollow.Stop();
		}
	}
	
	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_stopfollow.Start();
		}
	} 
	
	private void OnTimerTimeout()
	{
		GD.Print(_rayCast.GetCollider());
		GD.Print(_stopfollow.GetTimeLeft());
		MakePath();
	}
	
	private void OnChaseTimerTimeout()
	{
		_followPlayer = false;
		_rayCast.TargetPosition = _rayCast.ToLocal(_startPos.GlobalPosition);
		_rayCast.ForceRaycastUpdate();
		_goBack = true;
	}
}