using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace ImageEditor
{
    public partial class MainForm : Form
    {
        private PictureBox pictureBox;
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private Bitmap originalImage;
        private Bitmap currentImage;

        public MainForm()
        {
            InitializeComponent();
            InitializeImageEditor();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Image Editor";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);

            // Create menu strip
            CreateMenuStrip();
            
            // Create tool strip
            CreateToolStrip();
            
            // Create status strip
            CreateStatusStrip();
            
            // Create picture box
            CreatePictureBox();
            
            // Create dialogs
            CreateDialogs();
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateMenuStrip()
        {
            menuStrip = new MenuStrip();
            
            // File menu
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Open", null, OpenImage_Click);
            fileMenu.DropDownItems.Add("Save", null, SaveImage_Click);
            fileMenu.DropDownItems.Add("Save As", null, SaveAsImage_Click);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => this.Close());
            
            // Edit menu
            var editMenu = new ToolStripMenuItem("Edit");
            editMenu.DropDownItems.Add("Reset", null, ResetImage_Click);
            editMenu.DropDownItems.Add("Rotate Left", null, RotateLeft_Click);
            editMenu.DropDownItems.Add("Rotate Right", null, RotateRight_Click);
            editMenu.DropDownItems.Add("Flip Horizontal", null, FlipHorizontal_Click);
            editMenu.DropDownItems.Add("Flip Vertical", null, FlipVertical_Click);
            
            // Effects menu
            var effectsMenu = new ToolStripMenuItem("Effects");
            effectsMenu.DropDownItems.Add("Grayscale", null, Grayscale_Click);
            effectsMenu.DropDownItems.Add("Sepia", null, Sepia_Click);
            effectsMenu.DropDownItems.Add("Negative", null, Negative_Click);
            effectsMenu.DropDownItems.Add("Brightness", null, Brightness_Click);
            effectsMenu.DropDownItems.Add("Contrast", null, Contrast_Click);
            
            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(editMenu);
            menuStrip.Items.Add(effectsMenu);
            
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void CreateToolStrip()
        {
            toolStrip = new ToolStrip();
            toolStrip.Items.Add("Open", null, OpenImage_Click);
            toolStrip.Items.Add("Save", null, SaveImage_Click);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add("Reset", null, ResetImage_Click);
            toolStrip.Items.Add("Rotate L", null, RotateLeft_Click);
            toolStrip.Items.Add("Rotate R", null, RotateRight_Click);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add("Grayscale", null, Grayscale_Click);
            toolStrip.Items.Add("Sepia", null, Sepia_Click);
            toolStrip.Items.Add("Negative", null, Negative_Click);
            
            this.Controls.Add(toolStrip);
        }

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip();
            statusStrip.Items.Add("Ready");
            this.Controls.Add(statusStrip);
        }

        private void CreatePictureBox()
        {
            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BackColor = Color.LightGray;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            
            this.Controls.Add(pictureBox);
        }

        private void CreateDialogs()
        {
            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
            openFileDialog.Title = "Open Image";
            
            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JPEG Files|*.jpg|PNG Files|*.png|BMP Files|*.bmp|All Files|*.*";
            saveFileDialog.Title = "Save Image";
        }

        private void InitializeImageEditor()
        {
            UpdateStatus("Ready - Open an image to begin editing");
        }

        private void UpdateStatus(string message)
        {
            if (statusStrip.Items.Count > 0)
            {
                statusStrip.Items[0].Text = message;
            }
        }

        private void OpenImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    originalImage = new Bitmap(openFileDialog.FileName);
                    currentImage = new Bitmap(originalImage);
                    pictureBox.Image = currentImage;
                    UpdateStatus($"Opened: {Path.GetFileName(openFileDialog.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveImage_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No image to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(openFileDialog.FileName))
            {
                SaveAsImage_Click(sender, e);
                return;
            }

            try
            {
                currentImage.Save(openFileDialog.FileName);
                UpdateStatus($"Saved: {Path.GetFileName(openFileDialog.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAsImage_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No image to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentImage.Save(saveFileDialog.FileName);
                    UpdateStatus($"Saved as: {Path.GetFileName(saveFileDialog.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetImage_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            currentImage?.Dispose();
            currentImage = new Bitmap(originalImage);
            pictureBox.Image = currentImage;
            UpdateStatus("Image reset to original");
        }

        private void RotateLeft_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            currentImage.RotateFlip(RotateFlipType.Rotate270FlipNone);
            pictureBox.Image = currentImage;
            UpdateStatus("Rotated left");
        }

        private void RotateRight_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            currentImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox.Image = currentImage;
            UpdateStatus("Rotated right");
        }

        private void FlipHorizontal_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            currentImage.RotateFlip(RotateFlipType.RotateNoneFlipX);
            pictureBox.Image = currentImage;
            UpdateStatus("Flipped horizontally");
        }

        private void FlipVertical_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            currentImage.RotateFlip(RotateFlipType.RotateNoneFlipY);
            pictureBox.Image = currentImage;
            UpdateStatus("Flipped vertically");
        }

        private void Grayscale_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            ApplyGrayscale();
            pictureBox.Image = currentImage;
            UpdateStatus("Applied grayscale effect");
        }

        private void Sepia_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            ApplySepia();
            pictureBox.Image = currentImage;
            UpdateStatus("Applied sepia effect");
        }

        private void Negative_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            ApplyNegative();
            pictureBox.Image = currentImage;
            UpdateStatus("Applied negative effect");
        }

        private void Brightness_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox("Enter brightness value (-100 to 100):", "Brightness", "0");
            if (int.TryParse(input, out int brightness))
            {
                ApplyBrightness(brightness);
                pictureBox.Image = currentImage;
                UpdateStatus($"Applied brightness: {brightness}");
            }
        }

        private void Contrast_Click(object sender, EventArgs e)
        {
            if (currentImage == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox("Enter contrast value (-100 to 100):", "Contrast", "0");
            if (int.TryParse(input, out int contrast))
            {
                ApplyContrast(contrast);
                pictureBox.Image = currentImage;
                UpdateStatus($"Applied contrast: {contrast}");
            }
        }

        private void ApplyGrayscale()
        {
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color pixel = currentImage.GetPixel(x, y);
                    int gray = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114);
                    currentImage.SetPixel(x, y, Color.FromArgb(gray, gray, gray));
                }
            }
        }

        private void ApplySepia()
        {
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color pixel = currentImage.GetPixel(x, y);
                    int r = (int)(pixel.R * 0.393 + pixel.G * 0.769 + pixel.B * 0.189);
                    int g = (int)(pixel.R * 0.349 + pixel.G * 0.686 + pixel.B * 0.168);
                    int b = (int)(pixel.R * 0.272 + pixel.G * 0.534 + pixel.B * 0.131);
                    
                    r = Math.Min(255, r);
                    g = Math.Min(255, g);
                    b = Math.Min(255, b);
                    
                    currentImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
        }

        private void ApplyNegative()
        {
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color pixel = currentImage.GetPixel(x, y);
                    currentImage.SetPixel(x, y, Color.FromArgb(255 - pixel.R, 255 - pixel.G, 255 - pixel.B));
                }
            }
        }

        private void ApplyBrightness(int brightness)
        {
            brightness = Math.Max(-100, Math.Min(100, brightness));
            
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color pixel = currentImage.GetPixel(x, y);
                    int r = Math.Max(0, Math.Min(255, pixel.R + brightness));
                    int g = Math.Max(0, Math.Min(255, pixel.G + brightness));
                    int b = Math.Max(0, Math.Min(255, pixel.B + brightness));
                    currentImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
        }

        private void ApplyContrast(int contrast)
        {
            contrast = Math.Max(-100, Math.Min(100, contrast));
            double factor = (100.0 + contrast) / 100.0;
            
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color pixel = currentImage.GetPixel(x, y);
                    int r = Math.Max(0, Math.Min(255, (int)((pixel.R - 128) * factor + 128)));
                    int g = Math.Max(0, Math.Min(255, (int)((pixel.G - 128) * factor + 128)));
                    int b = Math.Max(0, Math.Min(255, (int)((pixel.B - 128) * factor + 128)));
                    currentImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                originalImage?.Dispose();
                currentImage?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
