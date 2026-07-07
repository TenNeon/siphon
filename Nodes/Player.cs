using Godot;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

public partial class Player : CharacterBody3D
{
    int _mainCameraIndex = 0;

    float _lookSensitivity_horizontal = 0.00005f;
    float _lookSensitivity_vertical = 0.0001f;
    Vector2 _rotationCommandAmount;
    float _rollAcceleration = 0.15f;
    Vector2 _linearAccelerationLeftRight = new Vector2 (0.5f, 0.5f );
    Vector2 _linearAccelerationDownUp = new Vector2(0.5f, 0.5f);
    Vector2 _linearAccelerationReverseForward = new Vector2(0.5f, 0.75f);

    Vector3 _angularVelocity = Vector3.Zero;

    public Camera3D MainCamera 
    { 
        get => cameras[_mainCameraIndex]; 
    }

    private List<Camera3D> cameras = [];

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;

        foreach (Node child in FindChildren("*", "Camera3D")) 
        {
            if (child is Camera3D c)
            {
                cameras.Add(c);
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        // Mouse in viewport coordinates.
        //if (@event is InputEventMouseButton eventMouseButton)
        //{
        //    GD.Print("Mouse Click/Unclick at: ", eventMouseButton.Position);
        //}
        //else if (@event is InputEventMouseMotion eventMouseMotion)
        //{
        //    GD.Print("Mouse Motion at: ", eventMouseMotion.Position);
        //    eventMouseMotion.Relative
        //}

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = (Input.MouseMode == Input.MouseModeEnum.Visible) ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
        }
        
        if (@event is InputEventMouseMotion eventMouseMotion)
        {
            // TODO translate mouse motion to radians intentionally
            _rotationCommandAmount = eventMouseMotion.ScreenRelative;
        }
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("next_camera"))
        {
            switchToNextCamera();

        }
        else if (Input.IsActionJustPressed("previous_camera"))
        {
            switchToNextCamera(true);
        }
    }

    private void switchToNextCamera(bool previous = false)
    {
        if (cameras.Count == 0)
        {
            GD.PrintErr("Tried to swap cameras but there are none?");
            return;
        }

        MainCamera.Current = false;
        _mainCameraIndex += (previous ? -1 : 1);
        _mainCameraIndex %= cameras.Count;
        MainCamera.Current = true;
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        // We create a local variable to store the input direction.
        Vector3 direction = Vector3.Zero;
        float roll = 0;

        // Our local movement frame is x-forward, y-up, z-right

        // We check for each move input and update the direction accordingly.

        if (Input.IsActionPressed("move_right"))
        {
            direction.X += _linearAccelerationLeftRight[1];
        }
        if (Input.IsActionPressed("move_left"))
        {
            direction.X -= _linearAccelerationLeftRight[0];
        }
        if (Input.IsActionPressed("move_back"))
        {
            direction.Z += _linearAccelerationReverseForward[0];
        }
        if (Input.IsActionPressed("move_forward"))
        {
            direction.Z -= _linearAccelerationReverseForward[1];
        }
        if (Input.IsActionPressed("move_up"))
        {
            direction.Y += _linearAccelerationDownUp[1];
        }
        if (Input.IsActionPressed("move_down"))
        {
            direction.Y -= _linearAccelerationDownUp[0];
        }
        if (Input.IsActionPressed("rotate_cw"))
        {
            roll -= 1.0f;
        }
        if (Input.IsActionPressed("rotate_ccw"))
        {
            roll += 1.0f;
        }

        // Move
        Velocity += Transform.Basis * direction;
        Velocity = (Velocity.LengthSquared() < 0.001f) ? Vector3.Zero : 0.9f * Velocity;
        Velocity = Velocity.Clamp(-15, 15);

        PhysicsRotation((float)deltaTime, roll);
        MoveAndSlide();
    }

    void PhysicsRotation(float dt, float roll)
    {
        // _angularVelocity

        // Modify _angularVelocity with input amounts scaled by angular acceleration
        // rotate with _angularVelocity


        float z_rotation = _rollAcceleration * roll * dt;
        _angularVelocity.Z -= z_rotation;
        _angularVelocity.Y -= _lookSensitivity_horizontal * _rotationCommandAmount.X;
        _angularVelocity.X -= _lookSensitivity_vertical * _rotationCommandAmount.Y;

        _rotationCommandAmount = Vector2.Zero;

        RotateObjectLocal(Vector3.Up, _angularVelocity.Y); // first rotate about Y
        RotateObjectLocal(Vector3.Right, _angularVelocity.X); // then rotate about X
        RotateObjectLocal(Vector3.Forward, _angularVelocity.Z); // then rotate about Z

        // angular friction
        _angularVelocity = (_angularVelocity.LengthSquared() < 0.00001f) ? Vector3.Zero : 0.8f * _angularVelocity;
    }
}