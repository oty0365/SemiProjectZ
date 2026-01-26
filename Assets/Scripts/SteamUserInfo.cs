using Steamworks;
using UnityEngine;

public static class SteamUserInfo
{
    public static string GetUserName() => SteamFriends.GetPersonaName();
    public static Sprite GetPlayerAvatar()
    {
        var iImage = SteamFriends.GetLargeFriendAvatar(SteamUser.GetSteamID());
        if (iImage == -1) return null;

        SteamUtils.GetImageSize(iImage, out var width, out var height);
        var data = new byte[width * height * 4];

        if (!SteamUtils.GetImageRGBA(iImage, data, (int)(width * height * 4))) return null;
        var flippedData = new byte[data.Length];
        var rowSize = (int)width * 4;
            
        for (var y = 0; y < height; y++)
        {
            System.Array.Copy(data, y * rowSize, flippedData, (height - 1 - y) * rowSize, rowSize);
        }
        var texture = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false);
        texture.LoadRawTextureData(flippedData);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
    }
}
