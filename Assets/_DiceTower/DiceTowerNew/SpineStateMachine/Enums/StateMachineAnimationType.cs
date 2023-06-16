namespace DiceTowerNew 
{
    /// <summary>Enum that contains each type of animation type used by characters</summary>
    public enum StateMachineAnimationType 
    {
        None = 0,
        Idle = 1,

        Death = 5,

        Attack = 10,
        GetHit = 20,

        Angry = 40,
        Happy = 50,
    }
}
