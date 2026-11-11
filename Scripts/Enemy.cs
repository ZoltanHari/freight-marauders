using Godot;
using System.Collections.Generic;	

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
	private Dictionary<Node2D, RayCast2D> _inFov = new Dictionary<Node2D, RayCast2D>();
	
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
	}

	public override void _PhysicsProcess(double delta)
	{
		foreach (RayCast2D things in _inFov.Values)
		{
			_rayCast = _inFov[things];
			_rayCast.TargetPosition = things.GlobalPosition - GlobalPosition;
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
		if (body is Player)
		{
			_followPlayer = true;
			_rayCast = new RayCast2D();
			_inFov[body] = _rayCast;
			AddChild(_rayCast);
		}
	}
	
	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_endChase.Start();
			_inFov[body].QueueFree();
			_inFov.Remove(body);
		}
	} 
	
	private void OnTimerTimeout()
	{
		MakePath();
	}
	
	private void OnChaseTimerTimeout()
	{
		_followPlayer = false;
		_goBack =  true;
	}
}