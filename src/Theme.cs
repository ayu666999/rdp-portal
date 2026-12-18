using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RDP_Portal {
    /**
     * Shared palette, fonts and small helpers for the modern flat UI.
     */
    public static class Theme {
        public static readonly Color Background = Color.FromArgb(243, 246, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentDark = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentDarker = Color.FromArgb(30, 64, 175);
        public static readonly Color AccentSoft = Color.FromArgb(219, 234, 254);
        public static readonly Color AccentSofter = Color.FromArgb(239, 246, 255);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 9.75F, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font ListTitleFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font ListSubFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);

        public static GraphicsPath RoundRect(Rectangle bounds, int radius) {
            return RoundRect(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), radius);
        }

        public static GraphicsPath RoundRect(RectangleF bounds, float radius) {
            var path = new GraphicsPath();
            float diameter = Math.Max(1f, radius * 2f);

            if (radius <= 0f) {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void RoundControl(Control control, int radius) {
            if (control.Width <= 0 || control.Height <= 0) {
                return;
            }

            using (var path = RoundRect(new Rectangle(0, 0, control.Width, control.Height), radius)) {
                var old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }
        }

        public static void StylePrimaryButton(Button button) {
            if (button is ModernButton primary) {
                primary.ButtonStyle = ModernButtonStyle.Primary;
                primary.CornerRadius = 8;
                primary.Font = BoldFont;
                primary.Cursor = Cursors.Hand;
                primary.Invalidate();
                return;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button button) {
            if (button is ModernButton secondary) {
                secondary.ButtonStyle = ModernButtonStyle.Secondary;
                secondary.CornerRadius = 8;
                secondary.Font = BaseFont;
                secondary.Cursor = Cursors.Hand;
                secondary.Invalidate();
                return;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = BorderStrong;
            button.BackColor = Surface;
            button.ForeColor = TextPrimary;
            button.Font = BaseFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleDangerButton(Button button) {
            if (button is ModernButton danger) {
                danger.ButtonStyle = ModernButtonStyle.Danger;
                danger.CornerRadius = 8;
                danger.Font = BaseFont;
                danger.Cursor = Cursors.Hand;
                danger.Invalidate();
                return;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            button.BackColor = Surface;
            button.ForeColor = Danger;
            button.Font = BaseFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleTextBox(TextBox textBox) {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Surface;
            textBox.ForeColor = TextPrimary;
            textBox.Font = BaseFont;
            textBox.AutoSize = false;
        }

        public static void StyleComboBox(ComboBox comboBox) {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Surface;
            comboBox.ForeColor = TextPrimary;
            comboBox.Font = BaseFont;
        }
    }

    /**
     * White rounded card with a subtle border, painted by hand for a cleaner look.
     */
    public class CardPanel : Panel {
        public int CornerRadius { get; set; } = 14;
        public Color BorderColor { get; set; } = Theme.Border;
        public Color FillColor { get; set; } = Theme.Surface;
        public Color CanvasColor { get; set; } = Theme.Background;

        public CardPanel() {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            BackColor = Theme.Background;
        }

        protected override void OnPaintBackground(PaintEventArgs e) {
            if (Width <= 0 || Height <= 0) {
                return;
            }

            e.Graphics.Clear(CanvasColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundRect(rect, CornerRadius))
            using (var brush = new SolidBrush(FillColor))
            using (var pen = new Pen(BorderColor, 1f)) {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    /**
     * Top banner with a blue gradient and soft decorative circles.
     */
    public class GradientHeaderPanel : Panel {
        public Color ColorFrom { get; set; } = Color.FromArgb(15, 23, 42);
        public Color ColorTo { get; set; } = Color.FromArgb(37, 99, 235);

        public GradientHeaderPanel() {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.FromArgb(15, 23, 42);
        }

        protected override void OnPaintBackground(PaintEventArgs e) {
            if (Width <= 0 || Height <= 0) {
                return;
            }

            var rect = ClientRectangle;
            using (var brush = new LinearGradientBrush(rect, ColorFrom, ColorTo, 0f)) {
                e.Graphics.FillRectangle(brush, rect);
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var soft = new SolidBrush(Color.FromArgb(16, 255, 255, 255))) {
                e.Graphics.FillEllipse(soft, rect.Width - 230, -120, 330, 330);
                e.Graphics.FillEllipse(soft, rect.Width - 80, 18, 180, 180);
                e.Graphics.FillEllipse(soft, rect.Width - 320, 74, 130, 130);
            }
        }
    }

    public enum ModernButtonStyle {
        Primary,
        Secondary,
        Danger,
    }

    /**
     * Button with a fully owner-drawn rounded background, border and text.
     * Avoids the broken/uneven borders that WinForms FlatStyle shows when a
     * rounded Region is clipped onto a standard button.
     */
    public class ModernButton : Button {
        private bool _hover;
        private bool _pressed;

        public ModernButtonStyle ButtonStyle { get; set; } = ModernButtonStyle.Secondary;
        public int CornerRadius { get; set; } = 8;
        public Color? CanvasColor { get; set; }

        public ModernButton() {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = Color.Transparent;
            Font = Theme.BaseFont;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e) {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent) {
            if (mevent.Button == MouseButtons.Left) {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent) {
            if (_pressed) {
                _pressed = false;
                Invalidate();
            }
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e) {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e) {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e) {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnTextChanged(EventArgs e) {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e) {
            if (Width <= 1 || Height <= 1) {
                return;
            }

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color canvas = CanvasColor ?? (Parent is CardPanel ? Theme.Surface : Theme.Background);

            Color fill;
            Color border;
            Color fore;
            switch (ButtonStyle) {
                case ModernButtonStyle.Primary:
                    if (!Enabled) {
                        fill = Color.FromArgb(147, 197, 253);
                        border = fill;
                        fore = Color.White;
                    } else if (_pressed) {
                        fill = Theme.AccentDarker;
                        border = fill;
                        fore = Color.White;
                    } else if (_hover) {
                        fill = Theme.AccentDark;
                        border = fill;
                        fore = Color.White;
                    } else {
                        fill = Theme.Accent;
                        border = fill;
                        fore = Color.White;
                    }
                    break;

                case ModernButtonStyle.Danger:
                    if (!Enabled) {
                        fill = Theme.Surface;
                        border = Theme.Border;
                        fore = Color.FromArgb(203, 213, 225);
                    } else if (_pressed) {
                        fill = Color.FromArgb(254, 202, 202);
                        border = Color.FromArgb(248, 113, 113);
                        fore = Theme.Danger;
                    } else if (_hover) {
                        fill = Theme.DangerSoft;
                        border = Color.FromArgb(248, 113, 113);
                        fore = Theme.Danger;
                    } else {
                        fill = Theme.Surface;
                        border = Color.FromArgb(252, 165, 165);
                        fore = Theme.Danger;
                    }
                    break;

                default:
                    if (!Enabled) {
                        fill = Theme.Surface;
                        border = Theme.Border;
                        fore = Color.FromArgb(148, 163, 184);
                    } else if (_pressed) {
                        fill = Theme.AccentSoft;
                        border = Color.FromArgb(147, 197, 253);
                        fore = Theme.TextPrimary;
                    } else if (_hover) {
                        fill = Theme.AccentSofter;
                        border = Color.FromArgb(147, 197, 253);
                        fore = Theme.TextPrimary;
                    } else {
                        fill = Theme.Surface;
                        border = Theme.BorderStrong;
                        fore = Theme.TextPrimary;
                    }
                    break;
            }

            using (var canvasBrush = new SolidBrush(canvas)) {
                g.FillRectangle(canvasBrush, ClientRectangle);
            }

            var shape = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = Theme.RoundRect(shape, CornerRadius)) {
                using (var brush = new SolidBrush(fill)) {
                    g.FillPath(brush, path);
                }
                using (var pen = new Pen(border, 1f)) {
                    g.DrawPath(pen, path);
                }
            }

            var textRect = ClientRectangle;
            if (_pressed) {
                textRect.Offset(0, 1);
            }

            TextRenderer.DrawText(
                g,
                Text ?? "",
                Font,
                textRect,
                fore,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if (Focused && ShowFocusCues) {
                var inner = new RectangleF(3.5f, 3.5f, Width - 7f, Height - 7f);
                using (var focusPath = Theme.RoundRect(inner, Math.Max(2, CornerRadius - 3)))
                using (var focusPen = new Pen(
                    ButtonStyle == ModernButtonStyle.Primary ? Color.FromArgb(190, 255, 255, 255) : Color.FromArgb(150, Theme.Accent),
                    1f)) {
                    focusPen.DashStyle = DashStyle.Dot;
                    g.DrawPath(focusPen, focusPath);
                }
            }
        }
    }
}
