using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGL;

namespace Solid
{
    public class GLContext
    {
        public GLView View;
        public Point Rotation;
        public bool IsInited;
        IntPtr HDC;
        IntPtr HRC;
        public IntPtr Handle {
            get
            {
                if(this.HRC == IntPtr.Zero)
                {
                    this.HDC = View.CreateGraphics().GetHdc();
                    var pfd = new Win32.PIXELFORMATDESCRIPTOR();
                    var index = Win32.ChoosePixelFormat(this.HDC, pfd);
                    Win32.SetPixelFormat(this.HDC, index, pfd);

                    this.HRC = Win32.wglCreateContext(this.HDC);
                }
                return HRC;
            }
        }
        public void DrawView()
        {
            if(this.Handle != IntPtr.Zero)
            {
                Win32.wglMakeCurrent(this.HDC, this.HRC);

                var vp = this.View.ClientRectangle;
               

                OpenGL.glViewport(vp.Left, vp.Top, vp.Width, vp.Height);

                var bg = this.View.BackColor;
                OpenGL.glClearColor(bg.R/255f, bg.G/255f, bg.B/255f, 1);
                OpenGL.glClear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);

                this.Init();
                this.DrawScene();
                Win32.SwapBuffers(this.HDC);
            }
        }
        void Init()
        {
            if (!this.IsInited)
            {
                OpenGL.glEnable(OpenGL.GL_DEPTH_TEST);
                OpenGL.glEnable(OpenGL.GL_CULL_FACE);
                OpenGL.glPolygonMode(OpenGL.GL_FRONT_AND_BACK, OpenGL.GL_LINE);
                this.IsInited = true;
            }
        }
        private void DrawScene()
        {
           

            OpenGL.glColor3f(1f, 0f, 0f);
            OpenGL.glLoadIdentity();

            OpenGL.glRotated(this.Rotation.Y, 0, 1, 0);
            OpenGL.glRotated(this.Rotation.X, 1, 0, 0);

            OpenGL.glScaled(0.5, 0.5, 0.5);

            //this.DrawCircle(); //Koło
            //this.DrawCone(); //Stożek
            //this.DrawCylinder(); //Walec
            this.DrawSphere(); //Kula
        }
        void DrawCircle()
        {
            var n = 50;
            var alpha = 2 * Math.PI / n;

            OpenGL.glBegin(OpenGL.GL_TRIANGLE_FAN);
            OpenGL.glVertex3f(0, 0, 0);
            for (var i = 0; i <= n; i++)
            {
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), 0);
            }
            OpenGL.glEnd();
        }
        void DrawCone()
        {
            var n = 50;
            var alpha = 2 * Math.PI / n;

            OpenGL.glBegin(OpenGL.GL_TRIANGLE_FAN);
            OpenGL.glVertex3f(0, 0, 0);
            for (var i = 0; i <= n; i++)
            {
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), 0);
            }
            OpenGL.glEnd();

            OpenGL.glBegin(OpenGL.GL_TRIANGLE_FAN);

            OpenGL.glVertex3f(0, 0, 1);
            for (var i = n; i >= 0; i--)
            {
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), 0);
            }
            OpenGL.glEnd();
        }
        void DrawCylinder()
        {
            var n = 50;
            var alpha = 2 * Math.PI / n;

            OpenGL.glBegin(OpenGL.GL_TRIANGLE_FAN);
            OpenGL.glVertex3f(0, 0, -1);
            for (var i = 0; i <= n; i++)
            {
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), -1);
            }
            OpenGL.glEnd();

            OpenGL.glBegin(OpenGL.GL_TRIANGLE_FAN);

            OpenGL.glVertex3f(0, 0, 1);
            for (var i = n; i >= 0; i--)
            {
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), 1);
            }
            OpenGL.glEnd();
            OpenGL.glBegin(OpenGL.GL_TRIANGLE_STRIP);
            for(var i = 0; i <= n; i++)
            {
                double cos = Math.Cos(i * alpha);
                double sin = Math.Sin(i * alpha);
                OpenGL.glVertex3d(cos, sin, -1);
                OpenGL.glVertex3d(cos, sin, 1);
            }
            OpenGL.glEnd();
        }
        void DrawSphere()
        {
            int stacks = 24;
            int slices = 48; 
            double r = 1.0;

            for (int i = 0; i < stacks; i++)
            {
                double phi1 = Math.PI * (-0.5 + (double)i / stacks);
                double phi2 = Math.PI * (-0.5 + (double)(i + 1) / stacks);

                double y1 = Math.Sin(phi1);
                double y2 = Math.Sin(phi2);
                double rc1 = Math.Cos(phi1);
                double rc2 = Math.Cos(phi2);

                OpenGL.glBegin(OpenGL.GL_TRIANGLE_STRIP);
                for (int j = 0; j <= slices; j++)
                {
                    double theta = 2.0 * Math.PI * j / slices;
                    double ct = Math.Cos(theta);
                    double st = Math.Sin(theta);

                    double x1 = rc1 * ct;
                    double z1 = rc1 * st;
                    double x2 = rc2 * ct;
                    double z2 = rc2 * st;

                    OpenGL.glVertex3d(r * x1, r * y1, r * z1);
                    OpenGL.glVertex3d(r * x2, r * y2, r * z2);
                }
                OpenGL.glEnd();
            }
        }

    }
}
