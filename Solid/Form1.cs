using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Solid
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Point StartPos;
        private void glView1_MouseDown(object sender, MouseEventArgs e)
        {
            StartPos = e.Location;
        }

        private void glView1_MouseMove(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left)
            {
                var rot = glView1.Context.Rotation;
                rot.Y += 180 * (e.X - StartPos.X) / Width;
                rot.X += 180 * (e.Y - StartPos.Y) / Height;
                glView1.Context.Rotation = rot;
                StartPos = e .Location;
                glView1.Invalidate();

            }
        }
    }
}
