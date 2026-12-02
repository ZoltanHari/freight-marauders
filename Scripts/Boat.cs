using Godot;
using System.Collections.Generic;

public partial class Boat : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 150f;
    [Export] public float RotationSpeed { get; set; } = 3.0f; 
    [Export] public float VerticalOffset { get; set; } = 35.0f;
    [Export] public float HorizontalOffset { get; set; } = -70.0f;
	private bool _playerInBoat;
	private bool _isPlayerNearBoat;
    private bool _canToggle = true;
	
	Player _player;
    Marker2D _seatMarker; 
    Area2D _area;
	Label _boatLabel;
	Ladder _ladder;
	Node _ogParent;
	AnimatedSprite2D _sprite;
    
	private readonly Dictionary<string, Vector2> _animationOffsets = new()
	{
		{ "up", new Vector2(-11, 0) },
		{ "down", new Vector2(0, 0) },
		{ "left", new Vector2(-6, 37) },
		{ "right", new Vector2(-7, 7) }
	};
	
	public override void _Ready()
	{
		_seatMarker = GetNode<Marker2D>("SeatMarker");
		_player = GetNode<Player>("/root/Game/Player");
        _area = GetNode<Area2D>("InteractArea");
        _boatLabel = GetNode<Label>("/root/Game/Boat/BoatText");
        _ladder = GetNode<Ladder>("/root/Game/CargoShip/Ladder");
        _sprite = GetNode<AnimatedSprite2D>("Sprite2D");
        _area.BodyEntered += OnBodyEntered;
		_area.BodyExited += OnBodyExited;
		_ogParent = _player.GetParent();
		_sprite.AnimationChanged += OnAnimationChanged;
	}
	public override void _PhysicsProcess(double delta)
	{
        if (Input.IsActionJustPressed("interact") && _canToggle)
        {
            ToggleVehicleState();
        }

        if (_playerInBoat)
        {
            /* float rotationDirection = Input.GetAxis("steer_left", "steer_right");
			Rotation += rotationDirection * RotationSpeed * (float)delta;

			float moveDirection = Input.GetAxis("move_forward", "move_backward");
			Velocity = Transform.Y * moveDirection * Speed; */
            
            var velocity = Vector2.Zero;
            
	        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
	        if (direction != Vector2.Zero)
	        {
		        velocity.X = direction.X * Speed * (float)delta;
	        }
	        else
	        {
		        velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
	        }
            
	        if (direction != Vector2.Zero)
	        {
		        velocity.Y = direction.Y * Speed * (float)delta;
	        }
	        else
	        {
		        velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
	        }

	        Position += velocity.Normalized() * Speed * (float)delta;

	        MoveAndSlide();
	        
	        if (Input.IsActionPressed("move_left"))
	        {
		        _sprite.Play("left");
	        }
	        
	        if (Input.IsActionPressed("move_right"))
	        {
		        _sprite.Play("right");
	        }
	        
	        if (Input.IsActionPressed("move_up"))
	        {
		        _sprite.Play("up");
	        }
	        
	        if (Input.IsActionPressed("move_down"))
	        {
		        _sprite.Play("down");
	        }
	        
        }

        if (!_playerInBoat && _isPlayerNearBoat)
        {
            StartInputCooldown();
            _boatLabel.Visible = true; 
        }

        else if (!_isPlayerNearBoat)
        {
            _boatLabel.Visible = false;
        }

        _boatLabel.GlobalPosition = GlobalPosition + new Vector2(HorizontalOffset, VerticalOffset);
	}

    private void ToggleVehicleState()
    {
        if (!_playerInBoat && _isPlayerNearBoat && !_ladder.IsPlayerNear)
        {
            EnterBoat();
        }

        else if (_playerInBoat)
        {
            ExitBoat();
        }
        
        StartInputCooldown();
    }

	private void EnterBoat()
    {
        _playerInBoat = true;
        
        _player.SetPhysicsProcess(false); 
        _player.SetProcessInput(false);

        _player.GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true; 

        _player.Reparent(this);

        _player.GlobalPosition = _seatMarker.GlobalPosition;

        _boatLabel.Visible = false;
    }

    private void ExitBoat()
{
    _playerInBoat = false;

    Vector2 exitPosition = GlobalPosition + new Vector2(0, 0); 

    _player.Reparent(_ogParent);

    _player.GlobalPosition = exitPosition;

    _player.SetPhysicsProcess(true);
    _player.SetProcessInput(true);
    _player.GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false; 
}


    private async void StartInputCooldown()
    {
        _canToggle = false;
        await ToSignal(GetTree().CreateTimer(0.2), "timeout");
        _canToggle = true;
    }

    private void OnBodyEntered(Node body)
    {
		if (body is Player)
		{
			_isPlayerNearBoat = true;
            _boatLabel.Visible = true; 
		}
	}

    private void OnBodyExited(Node2D body)
    {
        if (body is Player)
        {
            _isPlayerNearBoat = false;
		}
	}
    
    private void OnAnimationChanged()
    {
	    string currentAnim = _sprite.Animation;

	    if (_animationOffsets.TryGetValue(currentAnim, out Vector2 offset))
	    {
		    _sprite.Offset = offset;
	    }
	    
	    else
	    {
		    _sprite.Offset = Vector2.Zero;
	    }
    }
}