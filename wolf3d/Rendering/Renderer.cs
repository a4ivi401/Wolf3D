using System;
using Raylib_cs;
using wolf3d.Entities;
using wolf3d.World;

namespace wolf3d.Rendering
{
    public class Renderer
    {
        private readonly int _width;
        private readonly int _height;

        public Renderer(int width, int height)
        {
            _width = width;
            _height = height;
        }

        public void Render(Player player, Map map)
        {
            Raylib.DrawRectangle(0, 0, _width, _height / 2, Color.DarkGray);
            
            Raylib.DrawRectangle(0, _height / 2, _width, _height / 2, Color.Brown);

            for (int x = 0; x < _width; x++)
            {
                double rayAngle = (player.Angle - player.FOV / 2.0) + ((double)x / _width) * player.FOV;

                double distanceToWall = 0;
                bool hitWall = false;

                double eyeX = Math.Cos(rayAngle);
                double eyeY = Math.Sin(rayAngle);

                while (!hitWall && distanceToWall < 20.0) 
                {
                    distanceToWall += 0.05; 

                    int testX = (int)(player.X + eyeX * distanceToWall);
                    int testY = (int)(player.Y + eyeY * distanceToWall);

                    if (testX < 0 || testX >= map.Width || testY < 0 || testY >= map.Height)
                    {
                        hitWall = true;
                        distanceToWall = 20.0; 
                    }
                    else if (map.GetCell(testX, testY) != 0) 
                    {
                        hitWall = true;
                    }
                }
                
                distanceToWall *= Math.Cos(rayAngle - player.Angle);

                int ceiling = (int)(_height / 2.0 - _height / distanceToWall);
                int floor = _height - ceiling;
                int wallHeight = floor - ceiling;
                
                int colorIntensity = (int)(255 - (distanceToWall * 12));
                if (colorIntensity < 20) colorIntensity = 20;
                if (colorIntensity > 255) colorIntensity = 255;
                
                Color wallColor = new Color(0, 0, colorIntensity, 255);
                
                Raylib.DrawLine(x, ceiling, x, floor, wallColor);
            }
        }
    }
}