namespace RoomDecayMod.Graphics;

public class TextureManager
{
    private readonly Dictionary<string, byte[]> _textureCache = new();

    public void RegisterTexture(string name, byte[] pngBytes)
    {
        _textureCache[name] = pngBytes;
    }

    public byte[]? GetTexture(string name)
    {
        return _textureCache.TryGetValue(name, out var data) ? data : null;
    }

    public bool HasTexture(string name) => _textureCache.ContainsKey(name);
}
