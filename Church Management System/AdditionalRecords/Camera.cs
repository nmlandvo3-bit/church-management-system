using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Church_Management_System.Look;
using AForge.Video;
using AForge.Video.DirectShow;
using Church_Management_System.Security;

namespace Church_Management_System.AdditionalRecords
{
    /// <summary>Takes a photo with the computer's camera and saves it as a file.</summary>
    public partial class Camera : ChurchForm
    {
        /// <summary>Null while no camera is running.</summary>
        private VideoCaptureDevice videoCapture;

        public Camera()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            pictureBox1.BackColor = pictureBox2.BackColor = Theme.Page;
        }

        private void btnExpense_Click(object sender, EventArgs e)
        {
            if (videoCapture != null) return;
            Account.Try(() =>
            {
                var cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (cameras.Count == 0) throw new ChurchManagementSystem.Core.UserMessageException("No camera was found. Please connect a camera and try again.");
                videoCapture = new VideoCaptureDevice(cameras[0].MonikerString);
                videoCapture.NewFrame += Camera_NewFrame;
                videoCapture.VideoSourceError += Camera_Error;
                videoCapture.Start();
            });
        }

        // The camera calls these two from its own thread.
        private void Camera_NewFrame(object sender, NewFrameEventArgs e)
        {
            var frame = (Bitmap)e.Frame.Clone();
            if (!OnScreen(() => { if (sender == videoCapture) Show(pictureBox1, frame); else frame.Dispose(); })) frame.Dispose();
        }

        private void Camera_Error(object sender, VideoSourceErrorEventArgs e)
        {
            OnScreen(() =>
            {
                if (sender != videoCapture) return;
                StopCamera();
                Message("The camera could not be used. Another program may be using it.");
            });
        }

        private bool OnScreen(Action action)
        {
            try
            {
                BeginInvoke(action);
                return true;
            }
            catch (InvalidOperationException)
            {
                // The window has just been closed.
                return false;
            }
        }

        private void StopCamera()
        {
            VideoCaptureDevice device = videoCapture;
            videoCapture = null;
            if (device == null) return;
            device.NewFrame -= Camera_NewFrame;
            device.VideoSourceError -= Camera_Error;
            device.SignalToStop();
        }

        private static void Show(PictureBox box, Image image)
        {
            Image old = box.Image;
            box.Image = image;
            old?.Dispose();
        }

        private void Message(string text)
        {
            MessageBox.Show(text, "Camera", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Camera_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null) Message("Press Start and wait for the picture first.");
            else Show(pictureBox2, new Bitmap(pictureBox1.Image));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StopCamera();
            Show(pictureBox1, null);
            Show(pictureBox2, null);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
            {
                Message("Press Capture to take a photo first.");
                return;
            }

            using (var dialog = new SaveFileDialog { Title = "Save photo", Filter = "JPEG picture (*.jpg)|*.jpg", DefaultExt = "jpg", AddExtension = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (Account.Try(() => pictureBox2.Image.Save(dialog.FileName, ImageFormat.Jpeg))) Message("The photo is saved.");
            }
        }
    }
}
