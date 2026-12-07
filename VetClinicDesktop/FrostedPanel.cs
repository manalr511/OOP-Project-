using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VetClinicDesktop
{
    public class FrostedPanel : Panel
    {
        private int _cornerRadius = 0;
        private int _frostOpacity = 165;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; UpdateRegion(); InvalidateCache(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int FrostOpacity
        {
            get => _frostOpacity;
            set { _frostOpacity = value; InvalidateCache(); }
        }

        private Bitmap? _cachedCard;
        private Size _lastSize;
        private Point _lastLocation;

        public FrostedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(242, 246, 250);
        }

        public void InvalidateCache()
        {
            _cachedCard?.Dispose();
            _cachedCard = null;
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRegion();
            InvalidateCache();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            InvalidateCache();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;

            if (CornerRadius <= 0)
            {
                this.Region = null;
                return;
            }

            int r = Math.Min(CornerRadius, Math.Min(Width, Height) / 2);
            using (GraphicsPath path = GetRoundedPath(new Rectangle(0, 0, Width, Height), r))
            {
                this.Region = new Region(path);
            }
        }

        private void BuildCache()
        {
            if (Width <= 0 || Height <= 0) return;

            _cachedCard?.Dispose();
            _cachedCard = new Bitmap(Width, Height);
            _lastSize = Size;
            _lastLocation = Location;

            using (Graphics g = Graphics.FromImage(_cachedCard))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

                g.Clear(Color.FromArgb(242, 246, 250));

                if (Parent?.BackgroundImage != null)
                {
                    Image bg = Parent.BackgroundImage;
                    float scaleX = (float)bg.Width / Math.Max(1, Parent.ClientSize.Width);
                    float scaleY = (float)bg.Height / Math.Max(1, Parent.ClientSize.Height);

                    Rectangle srcRect = new Rectangle(
                        (int)(Location.X * scaleX),
                        (int)(Location.Y * scaleY),
                        Math.Max(1, (int)(Width * scaleX)),
                        Math.Max(1, (int)(Height * scaleY)));

                    int blurW = Math.Max(1, Width / 16);
                    int blurH = Math.Max(1, Height / 16);

                    using (Bitmap tiny = new Bitmap(blurW, blurH))
                    using (Graphics gTiny = Graphics.FromImage(tiny))
                    {
                        gTiny.InterpolationMode = InterpolationMode.Bilinear;
                        gTiny.DrawImage(bg, new Rectangle(0, 0, blurW, blurH), srcRect, GraphicsUnit.Pixel);

                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.DrawImage(tiny, new Rectangle(0, 0, Width, Height));
                    }
                }

                int topAlpha = Math.Min(255, FrostOpacity + 25);
                int botAlpha = Math.Min(255, FrostOpacity);

                using (LinearGradientBrush glassGrad = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(topAlpha, 255, 255, 255),
                    Color.FromArgb(botAlpha, 236, 242, 248),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(glassGrad, rect);
                }

                using (Pen borderPen = new Pen(Color.FromArgb(225, 255, 255, 255), 1.4f))
                {
                    if (CornerRadius <= 0)
                    {
                        g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
                    }
                    else
                    {
                        int r = Math.Min(CornerRadius, Math.Min(Width, Height) / 2);
                        if (Width > 4 && Height > 4 && r > 1)
                        {
                            using (GraphicsPath borderPath = GetRoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), r - 1))
                            {
                                g.DrawPath(borderPen, borderPath);
                            }
                        }
                    }
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (_cachedCard == null || _lastSize != Size || _lastLocation != Location)
            {
                BuildCache();
            }

            if (_cachedCard != null)
            {
                e.Graphics.DrawImageUnscaled(_cachedCard, 0, 0);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cachedCard?.Dispose();
            }
            base.Dispose(disposing);
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(2, radius * 2);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}