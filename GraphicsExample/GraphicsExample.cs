using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace GraphicsExample
{
    public partial class GraphicsExample : Form
    {
        public GraphicsExample()
        {
            InitializeComponent();
        }


        void DrawLine() 
        { 
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Red);
            float dx = DisplayPictureBox.Width / 2;
            float dy = DisplayPictureBox.Height / 2;
            float sx = DisplayPictureBox.Width/100f;
            float sy = DisplayPictureBox.Height/100f;
            
            g.TranslateTransform(dx, dy);

            g.ScaleTransform(sx, sy * -1);
            
            g.DrawLine(thePen,0,0,50,50);
            g.DrawEllipse(thePen,0,-50,50,100);

            g.Dispose();
            thePen.Dispose();
        }

        void DrawDart(int x, int y) 
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Blue, 1);
            int size = 25;

            g.DrawEllipse(thePen, x-size/2 ,y-size/2 ,size ,size);
            g.DrawLine(thePen, x - 3, y, x + 3, y);
            g.DrawLine(thePen, x, y - 3, x, y + 3);
            g.Dispose();
            thePen.Dispose();
        }

        void DrawImage() 
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Black);
            System.Drawing.Image image = System.Drawing.Image.FromFile("C:\\Users\\Micas\\OneDrive\\Documents\\Git\\Images\\DartBoard.jpg");
            
            g.DrawImage(image,0,0);

            g.Dispose();
            thePen.Dispose();
        }


        //Event Handlers----------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DrawLineButton_Click(object sender, EventArgs e)
        {
            int x = 100;
            int y = 100;
            //DrawLine();
            //DrawImage();
            //DrawDart(x,y);
        }
    }
}
