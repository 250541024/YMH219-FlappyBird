using System.Drawing;

namespace FlappyBird.Entities
{
    /// <summary>Kuşun çarpabileceği nesneler (engeller ve zemin) bu arayüzü uygular.</summary>
    public interface ICollidable
    {
        bool CollidesWith(Rectangle area);
    }
}
