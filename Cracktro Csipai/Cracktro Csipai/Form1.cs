//My own name in rainbow effect DONE
//Scrolling text that goes the same with the red-blue scanline with a cool message DONE
//ROTATO IMAGO (snowflake) DONE
//Animated Fire DONE
//Red Firey Banner with White Rhombus that scroll from the firey place DONE
//TODO
//last small touches

using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Cracktro_Csipai
{
    public partial class Form1 : Form
    {
        private int colorIndex;
        //for the Robert Rainbow Text
        private Color[] rainbowColors = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Indigo, Color.Violet };

        //Startposition of the Red/Blue Gradient scanline
        private int scanlinePosition = 220;
        //The direction and speed of the Red/Blue Gradient scanline
        private int scanlineDirection = 2; // 2 for downwards, -2 for upwards

        //Text with the scanline
        private int scrollSpeed = 2; // Adjust scroll speed as needed
        private int textPosition = 700;

        //Rotation angle for the snowflakes
        int cx = 70, cy = 100, rx = 150, ry = 150;
        private float rotationAngle;
        Bitmap personImage = Properties.Resources.White_Snowflake;

        // the 4 Rhombuses
        private int scrollSpeedR = 2;
        private int scrollSpeedR2 = 2;
        private int scrollSpeedR3 = 2;
        private int scrollSpeedR4 = 2;
        private int rhombusMaxWidth = 100;
        private int rhombusHeight = 80;
        private int offsetX = 0;
        private int offsetX2 = 0;
        private int offsetX3 = 0;
        private int offsetX4 = 0;
        private int rhombusWidth = 0;
        private int rhombusWidth2 = 0;
        private int rhombusWidth3 = 0;
        private int rhombusWidth4 = 0;
        private bool delayPassed = false;
        public Form1()
        {
            InitializeComponent();
        }

        Point[] Points = new Point[10];

        private void Form1_Load(object sender, EventArgs e)
        {
            //prevents flickering
            this.DoubleBuffered = true;

            this.Paint += new PaintEventHandler(Form1_Paint);

        }

        //for drawing
        private void Form1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {


            //Black Background
            e.Graphics.FillRectangle(Brushes.Black, new Rectangle(0, 0, 640, 480));
            //           e.Graphics.DrawString("Hello", this.Font,Brushes.White, 100,100);
            Font csfont1 = new Font("Snap ITC", 48, FontStyle.Bold);
            Font csfont2 = new Font("Trebuchet MS", 36, FontStyle.Bold);
            PointF cspoint1 = new PointF(180, 50);


            //Drawing the Red/Blue Gradient scanline
            using (Brush brush = new LinearGradientBrush(new Point(0, 0), new Point(0, ClientSize.Height),
                Color.Blue, Color.Red))
            {
                e.Graphics.FillRectangle(brush, 0, scanlinePosition - 70, ClientSize.Width, 100);
            }
            //Robert Background Light-Blue
            Color bgFontcolor = Color.FromArgb(102, 151, 242);
            using (Brush brush = new SolidBrush(bgFontcolor))
            {
                e.Graphics.FillRectangle(brush, 0, 40, 640, 20);
                e.Graphics.FillRectangle(brush, 0, 140, 640, 20);
            }
            //Robert Background Blue
            Color bgFontcolor2 = Color.FromArgb(145, 211, 250);
            using (Brush brush = new SolidBrush(bgFontcolor2))
            {
                e.Graphics.FillRectangle(brush, 0, 60, 640, 80);
            }
            //The rotating snowlakes
            Bitmap bmp = new Bitmap(personImage.Width, personImage.Height);
            //            GraphicsState state = e.Graphics.Save();

            e.Graphics.TranslateTransform(cx, cy);
            e.Graphics.RotateTransform(rotationAngle);
            e.Graphics.DrawImage(personImage, -rx / 2, -ry / 2, rx, ry);
            e.Graphics.DrawImage(personImage, -rx / 2, -ry / 2, rx, ry);
            //           e.Graphics.Restore(state);

            //            state = e.Graphics.Save();
            e.Graphics.ResetTransform();
            e.Graphics.TranslateTransform(550, cy);
            e.Graphics.RotateTransform(rotationAngle);
            e.Graphics.DrawImage(personImage, -rx / 2, -ry / 2, rx, ry);
            e.Graphics.DrawImage(personImage, -rx / 2, -ry / 2, rx, ry);
            e.Graphics.ResetTransform();
            //           e.Graphics.Restore(state);

            //Drawing the Robert rainbow-colored Name
            using (Brush brush = new SolidBrush(rainbowColors[colorIndex]))
            {
                e.Graphics.DrawString("Robert", csfont1, brush, cspoint1);
                //               e.Graphics.DrawString("Rainbow Effect!", Font, brush, new PointF(50, 50));
            }
            //Scroling Text

            SolidBrush brushText = new SolidBrush(Color.GreenYellow); // Change color as needed
            string text = "Das Wetter ändert sich ständig und wild!"; // Change text as needed

            // Draw the text
            e.Graphics.DrawString(text, csfont2, brushText, textPosition, scanlinePosition - 60);


            //Fire Background Yellow
            bgFontcolor = Color.FromArgb(240, 144, 19);
            using (Brush brush = new SolidBrush(bgFontcolor))
            {
                e.Graphics.FillRectangle(brush, 0, 320, 640, 20);
                e.Graphics.FillRectangle(brush, 0, 420, 640, 20);
            }
            //Robert Background Orange
            bgFontcolor2 = Color.FromArgb(242, 217, 46);
            using (Brush brush = new SolidBrush(bgFontcolor2))
            {
                e.Graphics.FillRectangle(brush, 0, 340, 640, 80);
            }
            //Drawing Rhombuses however I can

            int x = 320 + offsetX;
            int x2 = 320 + offsetX2;
            int x3 = 320 + offsetX3;
            int x4 = 320 + offsetX4;
            int y = 340;

            // Coloring the 2nd rhombuses (both left and right)
            Color rhombcolor2 = Color.FromArgb(255, 123, 41);
            SolidBrush brushRhomb2 = new SolidBrush(rhombcolor2);

            //Rhombus Left 1
            e.Graphics.FillPolygon(Brushes.Red, new Point[]
           {
                new Point(x, y),
                new Point(x + rhombusWidth / 2, y + rhombusHeight / 2),
                new Point(x, y + rhombusHeight),
                new Point(x - rhombusWidth / 2, y + rhombusHeight / 2)
           });
            //Rhombus Left 2 will be drawn delayed after Left 1
            if(delayPassed)
            {
                e.Graphics.FillPolygon(brushRhomb2, new Point[]
            {
                new Point(x2, y),
                new Point(x2 + rhombusWidth2 / 2, y + rhombusHeight / 2),
                new Point(x2, y + rhombusHeight),
                new Point(x2 - rhombusWidth2 / 2, y + rhombusHeight / 2)
            });
            }

            //Rhombus Right 3
            e.Graphics.FillPolygon(Brushes.Red, new Point[]
{
                new Point(x3, y),
                new Point(x3 + rhombusWidth3 / 2, y + rhombusHeight / 2),
                new Point(x3, y + rhombusHeight),
                new Point(x3 - rhombusWidth3 / 2, y + rhombusHeight / 2)
});
            //Rhombus Right 4
            if (delayPassed)
            {
                e.Graphics.FillPolygon(brushRhomb2, new Point[]
            {
                new Point(x4, y),
                new Point(x4 + rhombusWidth4 / 2, y + rhombusHeight / 2),
                new Point(x4, y + rhombusHeight),
                new Point(x4 - rhombusWidth4 / 2, y + rhombusHeight / 2)
            });
            }
            // Dispose of the brush (frees up resources)
            brushText.Dispose();
            brushRhomb2.Dispose();

        }

        private void tnrAppTimer_Tick(object sender, EventArgs e)
        {
            rotationAngle += 2; // Change the angle increment as needed
            this.Refresh();
        }

        //50 ms Interval
        private void RnbowTimer_Tick(object sender, EventArgs e)
        {
            // Update color index to the next color in the rainbow
            colorIndex = (colorIndex + 1) % rainbowColors.Length;


            //Rhombus tick for left
            offsetX -= scrollSpeedR;
            if (rhombusWidth < rhombusMaxWidth)
            {
                rhombusWidth += 2;
                if (rhombusWidth > rhombusMaxWidth)
                    rhombusWidth = rhombusMaxWidth;
            }
            else
                scrollSpeedR = 4;
            if (offsetX < -140)
            {
                delayPassed = true;
            }
            if (offsetX <= -400)
            {
                offsetX = 0;
                rhombusWidth = 0;
                scrollSpeedR = 2;
            }
            if (delayPassed == true)
            {
                offsetX2 -= scrollSpeedR2;
            }
            if (rhombusWidth2 < rhombusMaxWidth && delayPassed == true)
            {
                rhombusWidth2 += 2;
                if (rhombusWidth2 >= rhombusMaxWidth)
                {
                    rhombusWidth2 = rhombusMaxWidth;
                    scrollSpeedR2 = 4;
                }

            }

            //Rhombus tick for right
            offsetX3 += scrollSpeedR3;
            if (rhombusWidth3 < rhombusMaxWidth)
            {
                rhombusWidth3 += 2;
                if (rhombusWidth3 > rhombusMaxWidth)
                    rhombusWidth3 = rhombusMaxWidth;
            }
            else
                scrollSpeedR3 = 4;
 /*           if (offsetX3 < -140)
            {
                delayPassed = true;
            }
 */
            if (offsetX3 >= 400)
            {
                offsetX3 = 0;
                rhombusWidth3 = 0;
                scrollSpeedR3 = 2;
            }
            if (delayPassed == true)
            {
                offsetX4 += scrollSpeedR4;
            }
            if (rhombusWidth4 < rhombusMaxWidth && delayPassed == true)
            {
                rhombusWidth4 += 2;
                if (rhombusWidth4 >= rhombusMaxWidth)
                {
                    rhombusWidth4 = rhombusMaxWidth;
                    scrollSpeedR4 = 4;
                }

            }
            //reset both of the second Rhombuses
            if (offsetX2 <= -400)
            {
                offsetX2 = 0;
                rhombusWidth2 = 0;
                scrollSpeedR2 = 2;
                delayPassed = false;
            }
            if (offsetX4 >= 400)
            {
                offsetX4 = 0;
                rhombusWidth4 = 0;
                scrollSpeedR4 = 2;
            }
            Invalidate();
        }


        // 5 ms Interval
        private void timer1_Tick(object sender, EventArgs e)
        {
            //Move the scanline depending on Direction
            scanlinePosition += scanlineDirection;
            textPosition -= scrollSpeed;

            //Reverse direction when close to top/bottom
            if (scanlinePosition <= 220 || scanlinePosition >= ClientSize.Height - 140)
            {
                scanlineDirection *= -1;
            }

            //reset the position of text to original after a while, the < number matters depending of the length of the text
            if (textPosition < -1000)
                textPosition = 700;
            Invalidate();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
