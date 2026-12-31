
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace makonggame
{
    public class FormResizer
    {
        private Form form;

        private Dictionary<Control, Rectangle> originalBounds =
            new Dictionary<Control, Rectangle>();

        private Dictionary<Control, Size> originalParentSizes =
            new Dictionary<Control, Size>();

        private Dictionary<Control, float> originalFontSizes =
            new Dictionary<Control, float>();

        public FormResizer(Form form)
        {
            this.form = form;

            SaveControls(form.Controls);

            form.Resize += Form_Resize;
        }

        private void SaveControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                originalBounds[c] = c.Bounds;
                originalParentSizes[c] = c.Parent.ClientSize;
                originalFontSizes[c] = c.Font.Size;

                SaveControls(c.Controls);
            }
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            ResizeControls(form.Controls);
        }

        private void ResizeControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                Size oldParent = originalParentSizes[c];
                Size newParent = c.Parent.ClientSize;

                if (oldParent.Width == 0 || oldParent.Height == 0)
                    continue;

                float widthRatio =
                    (float)newParent.Width / oldParent.Width;

                float heightRatio =
                    (float)newParent.Height / oldParent.Height;

                Rectangle original = originalBounds[c];

                c.Bounds = new Rectangle(
                    (int)(original.X * widthRatio),
                    (int)(original.Y * heightRatio),
                    Math.Max(1, (int)(original.Width * widthRatio)),
                    Math.Max(1, (int)(original.Height * heightRatio))
                );

                // Increase text size based on the larger scaling ratio
                float fontRatio = Math.Max(widthRatio, heightRatio);

                c.Font = new Font(
                    c.Font.FontFamily,
                    Math.Max(8, originalFontSizes[c] * fontRatio),
                    c.Font.Style
                );

                ResizeControls(c.Controls);
            }
        }
    }
}
