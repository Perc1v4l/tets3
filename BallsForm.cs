using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GravityBalls
{
	public class BallsForm : Form
	{
		private Timer timer;
		private WorldModel world;
		private Font font;
		private WorldModel CreateWorldModel()
		{
			var w = new WorldModel
			{
				WorldHeight = ClientSize.Height,
				WorldWidth = ClientSize.Width,
				BallRadius = 10
			};

			//koords 
			w.PlayerX = w.WorldWidth - (w.PlayerWidth + 30);
			w.PlayerY = w.WorldHeight / 2;
			w.BallX = w.WorldHeight / 2;
			w.BallY = w.BallRadius;
		

			w.EnemyX = 30;
			w.EnemyY = w.WorldHeight / 2;

			w.BallX = w.WorldHeight / 2;

            return w;

        }

		protected override void OnResize(EventArgs e)
		{
			
			base.OnResize(e);
			world.PlayerX = world.WorldWidth - (world.PlayerWidth + 30);
			world.EnemyX = 30;
			world.WorldHeight = ClientSize.Height;
			world.WorldWidth = ClientSize.Width;
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			DoubleBuffered = true;
			BackColor = Color.Black;
			world = CreateWorldModel();
			timer = new Timer { Interval = 30 };
			timer.Tick += TimerOnTick;
			timer.Start();
			world.WorldHeight = ClientSize.Height;
			world.WorldWidth = ClientSize.Width;


			font = new Font(FontFamily.GenericMonospace, 14.0F);
		}

		private void TimerOnTick(object sender, EventArgs eventArgs)
		{
			world.SimulateTimeframe(timer.Interval / 1000d);
			Invalidate();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			var g = e.Graphics;
			g.SmoothingMode = SmoothingMode.HighQuality;
			var points = string.Format("{0} | {1}", world.EnemyPoint, world.PlayerPoint);

			g.DrawString(points, font, Brushes.White, (float)world.WorldWidth /2, 10);



			g.FillRectangle(Brushes.Red,
			(float)world.PlayerX,
			(float)world.PlayerY,
			(float)world.PlayerWidth,
			(float)world.PlayerHeight);
            g.FillRectangle(Brushes.Blue,
            (float)world.EnemyX,
            (float)world.EnemyY,
            (float)world.EnemyWidth,
            (float)world.EnemyHeight);



            g.FillEllipse(Brushes.GreenYellow,
				(float)(world.BallX - world.BallRadius),
				(float)(world.BallY - world.BallRadius),
				2 * (float)world.BallRadius,
				2 * (float)world.BallRadius);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			Text = string.Format("Cursor ({0}, {1})", e.X, e.Y);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.W)
			{
				if ( !(world.PlayerY <= 0))
				{

			

				world.PlayerY -= world.PlayerSpeed;
				}			
			}
			if (e.KeyCode == Keys.S)
			{
				if (!(world.PlayerY + world.PlayerHeight >= world.WorldHeight))
				{
					world.PlayerY += world.PlayerSpeed;
				}
			
			}
		}
			

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BallsForm
            // 
            this.ClientSize = new System.Drawing.Size(1230, 715);
            this.Name = "BallsForm";
            this.Load += new System.EventHandler(this.BallsForm_Load);
            this.ResumeLayout(false);

        }

        private void BallsForm_Load(object sender, EventArgs e)
        {

        }
    }
}