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
        IntPtr HDC;
        IntPtr HRC;
        public IntPtr Handle {
            get
            {
                if(HRC == IntPtr.Zero)
                {
                    HDC = View.CreateGraphics().GetHdc();
                    var pfd = new Win32.PIXELFORMATDESCRIPTOR();
                    var index = Win32.ChoosePixelFormat(HDC, pfd);
                    Win32.SetPixelFormat(HDC, index, pfd);

                    HRC = Win32.wglCreateContext(HDC);
                }
                return HRC;
            }
        }
        public void DrawView()
        {
            if(Handle != IntPtr.Zero)
            {
                Win32.wglMakeCurrent(HDC, HRC);

                var vp = View.ClientRectangle;
               

                OpenGL.glViewport(vp.Left, vp.Top, vp.Width, vp.Height);

                var bg = View.BackColor;
                OpenGL.glClearColor(bg.R/255f, bg.G/255f, bg.B/255f, 1);
                OpenGL.glClear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);

                DrawScene();
                Win32.SwapBuffers(HDC);
            }
        }

        private void DrawScene()
        {
           

            OpenGL.glColor3f(1f, 0f, 0f);
            OpenGL.glLoadIdentity();

            OpenGL.glRotated(Rotation.Y, 0, 1, 0);
            OpenGL.glRotated(Rotation.X, 1, 0, 0);

            OpenGL.glScaled(0.5, 0.5, 0.5);

            DrawCircle();
        }
        void DrawCircle()
        {
            var n = 10;
            var alpha = 2 * Math.PI / n;
            OpenGL.glBegin(OpenGL.GL_TRIANGLES);
            for(var i = 0; i < n; i++)
            {
                OpenGL.glVertex3f(0, 0, 0);
                OpenGL.glVertex3d(Math.Cos(i * alpha), Math.Sin(i * alpha), 0);
                OpenGL.glVertex3d(Math.Cos((i + 1) * alpha), Math.Sin((i + 1) * alpha), 0);
            }
            OpenGL.glEnd();
        }
    }
}
