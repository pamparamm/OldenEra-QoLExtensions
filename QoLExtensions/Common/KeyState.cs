namespace QoLExtensions.Common;

public class KeyState
{
    private bool _wasActive;

    public bool Active { get; private set; }
    public bool Switch { get; private set; }
    public bool JustPressed { get; private set; }
    public bool JustReleased { get; private set; }

    public void SwitchState(bool isKeyActive)
    {
        Active = isKeyActive;
        JustPressed = false;
        JustReleased = false;

        if (!_wasActive && isKeyActive)
        {
            Switch = !Switch;
            JustPressed = true;
        }

        if (_wasActive && !isKeyActive)
        {
            JustReleased = true;
        }

        _wasActive = isKeyActive;
    }
}