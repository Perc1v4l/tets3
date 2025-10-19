using System;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace GravityBalls
{
	public class WorldModel
	{
		public double BallX;
		public double BallY;
		public double BallRadius;
		public double WorldWidth;
		public double WorldHeight;
		public double BallVx = 400;
		public double BallVy = 300;

		public double PlayerX;
		public double PlayerY;
		public double PlayerHeight = 80;
		public double PlayerWidth = 20;
		public double PlayerSpeed = 10;
		public int PlayerPoint = 0;
        
        public double EnemyX;
        public double EnemyY;
        public double EnemyHeight = 80;
        public double EnemyWidth = 20;
        public double EnemySpeed = 10;
        public int EnemyPoint = 0;



        public void SimulateTimeframe(double dt)
        {
            Moveball(dt);
            ApplyWallBouncing();
            ApplyPlayerBouncing();
            ApplyEnemyBouncing();
            ApplyEnemyMove();
            ApplyPoint();
        }

        private void ApplyPoint()
        {
            if(BallX + BallRadius == WorldWidth)
            {
                EnemyPoint++;
            }
            if (BallX - BallRadius ==0)
            {
                PlayerPoint++;
            }
        }


        
        private void ApplyEnemyMove()
        {
            if (EnemyY + EnemyHeight / 2 < BallY)
            {
                EnemyY += EnemySpeed; 
            }
            if (EnemyY + EnemyHeight / 2 > BallY)
            {
                EnemyY -= EnemySpeed;
            }
        }

        private void ApplyEnemyBouncing()
        {
            if (BallX - BallRadius <= EnemyX + EnemyWidth
                && BallY + BallRadius >= EnemyY
                && BallY - BallRadius <= EnemyY + EnemyHeight)
            {
                BallVx = -BallVx;
            }
        }
        private void  ApplyPlayerBouncing()
        {
            if (BallX + BallRadius >= PlayerX
                && BallY + BallRadius >= PlayerY
                && BallY - BallRadius <= PlayerY + PlayerHeight)
            {
                BallVx = -BallVx;
            }

        }
       
       
        private void Moveball(double dt)
        {
            BallY = Math.Min(BallY + BallVy * dt, WorldHeight - BallRadius);
            BallX = Math.Min(BallX + BallVx * dt, WorldWidth - BallRadius);
        }

        private void ApplyWallBouncing()
        {
            if (BallY + BallRadius >= WorldHeight || BallY - BallRadius <= 0)
                BallVy = -BallVy;
            if (BallX + BallRadius >= WorldWidth || BallX - BallRadius <= 0)
                BallVx = -BallVx;
        }
    }
}