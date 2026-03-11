using System;
using System.Drawing;
using System.Windows.Forms;

namespace Circulo3DApp
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private float angle = 0;

        public Form1()
        {
            this.DoubleBuffered = true; // Evita que a tela pisque
            this.BackColor = Color.White;
            this.Size = new Size(600, 600);
            this.Text = "Esfera 3D Wireframe";

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 20; // ~50 FPS
            timer.Tick += (s, e) => {
                angle += 0.02f; // Incrementa a rotação
                this.Invalidate(); // Força o redesenho
            };
            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int radius = 200;
            int centerX = this.Width / 2;
            int centerY = this.Height / 2;
            
            // Pen azul suave como na imagem
            Pen bluePen = new Pen(Color.FromArgb(100, 0, 102, 204), 1);

            // Resolução da malha
            int latSteps = 20; // Linhas horizontais
            int lonSteps = 20; // Linhas verticais

            // Desenhar Longitudes (Linhas verticais que se encontram nos polos)
            for (int j = 0; j < lonSteps; j++)
            {
                double lon = 2 * Math.PI * j / lonSteps + angle;
                PointF[] points = new PointF[latSteps + 1];

                for (int i = 0; i <= latSteps; i++)
                {
                    double lat = Math.PI * i / latSteps - Math.PI / 2;
                    points[i] = Project(lat, lon, radius, centerX, centerY);
                }
                g.DrawCurve(bluePen, points);
            }

            // Desenhar Latitudes (Círculos horizontais)
            for (int i = 1; i < latSteps; i++)
            {
                double lat = Math.PI * i / latSteps - Math.PI / 2;
                PointF[] points = new PointF[lonSteps + 1];

                for (int j = 0; j <= lonSteps; j++)
                {
                    double lon = 2 * Math.PI * j / lonSteps + angle;
                    points[j] = Project(lat, lon, radius, centerX, centerY);
                }
                g.DrawPolygon(bluePen, points);
            }
        }

        // Converte Coordenadas Esféricas para Projeção 2D (Cartesiana)
        private PointF Project(double lat, double lon, int radius, int cx, int cy)
        {
            // Fórmulas de conversão esférica:
            // x = R * cos(lat) * cos(lon)
            // y = R * sin(lat)
            // z = R * cos(lat) * sin(lon)
            
            double x = radius * Math.Cos(lat) * Math.Cos(lon);
            double y = radius * Math.Sin(lat);
            double z = radius * Math.Cos(lat) * Math.Sin(lon);

            // Simulação simples de perspectiva (dividir pela "profundidade" Z)
            float factor = (float)(radius / (radius + z * 0.5)); 
            
            return new PointF(
                (float)(cx + x * factor),
                (float)(cy + y * factor)
            );
        }
    }
}