namespace BulletHell.Architecture
{
    public interface ISpatialEntity
    {
        double X { get; }
        double Y { get; }
        int Width { get; }
        int Height { get; }
        SplashKitSDK.Rectangle Hitbox { get; }
    }
}