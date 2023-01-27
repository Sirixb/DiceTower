using System;

[Serializable]
public class EnterBattleResponse
{
    public bool isEntered;
}

[Serializable]
public class EnterRoomResponse
{
    public int floor;
    public int roomIndex;
}