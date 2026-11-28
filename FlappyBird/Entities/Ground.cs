using System.Drawing;
using FlappyBird.Controls;
using FlappyBird.Core;

namespace FlappyBird.Entities
{
    /// <summary>Oyun alanının altındaki zemin. Kuş zemine değerse oyun biter.</summary>
    public class Ground : GameObject, ICollidable
    {
        public Ground(GroundControl view) : base(view)
        {
            view.Size = new Size(GameSettings.AreaWidth, GameSettings.GroundHeight);
            MoveTo(0, GameSettings.PlayAreaBottom);
        }

        /// <summary>Zemindeki çimen deseni oyun hızıyla kayar.</summary>
        public void Scroll(float speed)
        {
            ((GroundControl)View).Scroll(speed);
        }

        public bool CollidesWith(Rectangle area) => area.Bottom >= GameSettings.PlayAreaBottom;
    }
}
