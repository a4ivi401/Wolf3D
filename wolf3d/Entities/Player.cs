using System.Xml.Linq;
using wolf3d.World;

namespace wolf3d.Entities;

public class Player : GameObject
{
    public double Angle { get; set; }
    public double FOV { get; set; } = Math.PI / 3.0;

    private readonly double _moveSpeed = 4.0;
    private readonly double _rotateSpeed = 2.5;

    private readonly double _collosionBuffer = 0.2;

    public void Rotate(int direction, float dt)
    {
        Angle += direction * _rotateSpeed * dt;
    }

    public void Move(int direction, Map map, float dt)
    {
        double step = direction * _moveSpeed * dt;
        double nextX = X + Math.Cos(Angle) * step;
        double nextY = Y + Math.Sin(Angle) * step;

        double checkX = nextX + Math.Sign(Math.Cos(Angle) * direction) * _collosionBuffer;
        double checkY = nextY + Math.Sign(Math.Sin(Angle) * direction) * _collosionBuffer;
        
        if (map.GetCell((int)checkX, (int)Y) == 0)
        {
            X = nextX;
        }

        if (map.GetCell((int)X, (int)checkY) == 0)
        {
            Y = nextY;
        }
    }
}