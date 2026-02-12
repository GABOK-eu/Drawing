using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Рисовалка
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            PictureBox.Size = new Size(800, 800);
            g = Graphics.FromImage(map);
            PictureBox.Image = map;
        }
        private bool isMouse = false;

        private string saveDirectory = "";
        private class ArrayPoints
        {
            public bool[,] points;
            public int rectResolution;
            public ArrayPoints()
            {
                points = new bool[4,4];
                rectResolution = 200;
            }
            public int[] SetPoint(int x, int y)
            {        
                int bx = x / rectResolution;
                int by = y / rectResolution;                
                this.points[by, bx] = true;
                return new int[] { bx, by };          
            }
        }
        private ArrayPoints AP = new ArrayPoints();
        Bitmap map = new Bitmap(800, 800);
        Graphics g;

        Pen pen = new Pen(Color.Black, 3f);
        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            isMouse = true;
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isMouse = false;
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouse && e.X <800 && e.X>0 && e.Y<800 && e.Y>0)
            {
                int[] buf = AP.SetPoint(e.X, e.Y);
                g.FillRectangle(new SolidBrush(Color.Black), buf[0]*AP.rectResolution, buf[1]* AP.rectResolution, AP.rectResolution, AP.rectResolution);
                PictureBox.Invalidate();
                
            }
            else { return; }

        }

        private void UpdateResolutionButton_Click(object sender, EventArgs e)
        {
            AP.points = new bool[(int)ResolutionNumeric.Value, (int)ResolutionNumeric.Value];
            AP.rectResolution = 800 / (int)ResolutionNumeric.Value;
            g.Clear(PictureBox.BackColor);
            PictureBox.Image = map;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            g.Clear(PictureBox.BackColor);
            PictureBox.Image = map;
            Array.Clear(AP.points, 0, AP.points.Length);
        }

        private void BrowserDialog_HelpRequest(object sender, EventArgs e)
        {

        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            if (BrowserDialog.ShowDialog() == DialogResult.OK)
            {
                saveDirectory = BrowserDialog.SelectedPath;
                PathTextBox.Text = saveDirectory;
                numberFiles = 0;
            }
        }
        private int numberFiles = 0;
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(saveDirectory))
            {
                MessageBox.Show("Сначала выберите папку для сохранения!");
            }
            else
            {
                while (File.Exists($"{saveDirectory}\\{numberFiles}.txt"))
                {
                    numberFiles++;
                }       
                try
                {
                    
                    string buf = "";
                    for (int i = 0; i < AP.points.GetLength(0); i++)
                    {
                        for (int j = 0; j < AP.points.GetLength(0); j++)
                        {
                            if(AP.points[i, j])
                            {
                                buf += '#';
                            }
                            else
                            {
                                buf += '.';
                            }            
                        }
                        buf += '\n';
                    }
                    buf += ResultNumeric.Value;
                    File.AppendAllText($"{saveDirectory}\\{numberFiles}.txt", buf);
                    
                    g.Clear(PictureBox.BackColor);
                    PictureBox.Image = map;
                    Array.Clear(AP.points, 0, AP.points.Length);
                    if (IncrementBox.Checked) {
                        ResultNumeric.Value = (ResultNumeric.Value + 1) % 10;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
            
        }
        private void PictureBox_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }

}
