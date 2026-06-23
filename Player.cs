using UnityEngine;

public enum player
{
    None,
    Player1,
    Player2
}

public static class Player
{

    public static player ChangeTurn(this player player_current)
    {
        switch (player_current)
        {

            case player.Player1: return player.Player2;
            case player.Player2: return player.Player1;
            default: return player.None;
        }
        ;

    }
}