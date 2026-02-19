using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            Pen thePen = new Pen(Color.Black);

            g.DrawLine(thePen,0,0,100,100);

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
            DrawLine();
            DrawDart(x,y);
        }
    }
}
