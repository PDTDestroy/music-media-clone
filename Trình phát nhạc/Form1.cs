using AxWMPLib;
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

namespace Trình_phát_nhạc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Chuyển dấu danh sách
        private void Nutphat_Click(object sender, EventArgs e)
        {
            Htron.Top = Nutphat.Top + 12;
            bunifuPages1.SetPage(1);
        }
        private void Nutkpha_Click(object sender, EventArgs e)
        {
            Htron.Top = Nutkpha.Top + 15;
            System.Diagnostics.Process.Start("https://zingmp3.vn/");
        }
        private void Nutalbum_Click(object sender, EventArgs e)
        {
            Htron.Top = NutNgheganday.Top + 15;
            bunifuPages1.SetPage(2);
        }
        private void Nutdsach_Click(object sender, EventArgs e)
        {
            Htron.Top = Nutdsach.Top + 15;
            bunifuPages1.SetPage(0);
        }
        //Nút thoát
        private void Nthoat_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        // Thêm dữ liệu từ thư mục
        private void bunifuButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Mp3 Files (*.mp3)|*.mp3";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    DateTime createdDate = File.GetLastWriteTime(fileName);
                    string nghesi = "unknown";
                    string album = "unknown";
                    string url = "file:///" + fileName.Replace("\\", "/");

                    try
                    {
                        TagLib.File file = TagLib.File.Create(fileName);
                        if (file.Tag != null)
                        {
                            nghesi = file.Tag.FirstAlbumArtist ?? file.Tag.FirstArtist ?? "unknown";
                            album = file.Tag.Album ?? "unknown";
                        }
                    }
                    catch (Exception)
                    {
                        nghesi = "unknown";
                        album = "unknown";
                    }
                    dataGridView1.Rows.Add(Path.GetFileName(fileName), url, nghesi, album, createdDate);
                }
            }
        }
        // Ẩn cột đường dẫn
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns[2].Visible = false;
        }
        // Chọn bài hát từ danh sách
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string duongdan = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                Album.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                Nsi.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                Chaynhac.URL = duongdan;
                Chaynhac.Ctlcontrols.play();
                bunifuPages1.SetPage(1);
            }
        }
        // Nút dừng
        private int solanbam;
        private void Ndung_Click(object sender, EventArgs e)
          {
            solanbam++;

            if (solanbam % 2 == 0)
            {
                Chaynhac.Ctlcontrols.play();
            }
            else if (solanbam % 2 != 0)
            {
                Chaynhac.Ctlcontrols.pause();
            }
        }
         //Kiểm tra trạng thái của phát nhạc
          private void Chaynhac_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
          {
            ten.Text = Chaynhac.currentMedia.name;

            if (Chaynhac.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                Chude.Text = "Đang phát: " + Chaynhac.currentMedia.name;
                Nutphat.Text = "Đang chơi...";
                Tchay.Maximum = (int)Chaynhac.currentMedia.duration;
                Tchay.Value = (int)Chaynhac.Ctlcontrols.currentPosition;
                timer1.Start();
            }
            else if (Chaynhac.playState == WMPLib.WMPPlayState.wmppsPaused)
            {
                Chude.Text = "Tạm dừng: " + Chaynhac.currentMedia.name;
                Nutphat.Text = "Tạm dừng";
                timer1.Stop();
            }
            else if (Chaynhac.playState == WMPLib.WMPPlayState.wmppsStopped)
            {
                Chude.Text = "Chủ đề bài hát";
                Nutphat.Text = "Không có nhạc.....";
                timer1.Stop();
                Tchay.Value = 0;
            }
        }
          // Tìm kiếm
          private void Ntkiem_Click(object sender, EventArgs e)
          {
              string k = tkiem.Text.ToLower();

              foreach (DataGridViewRow row in dataGridView1.Rows)
              {
                  string title = row.Cells[0].Value.ToString().ToLower();
                  string artist = row.Cells[2].Value.ToString().ToLower();
                  string album = row.Cells[3].Value.ToString().ToLower();

                  if (title.Contains(k) || artist.Contains(k) || album.Contains(k))
                  {
                      row.Visible = true;
                  }
                  else
                  {
                      row.Visible = false;
                  }
              }
          }
        // Tìm kiếm nhanh
          private void tkiem_TextChanged(object sender, EventArgs e)
          {
              Ntkiem.PerformClick();
          }
        // Nút tiến
        private void Nnext_Click(object sender, EventArgs e)
        {
            int biendem = dataGridView1.SelectedRows[0].Index;

            if (biendem < dataGridView1.Rows.Count - 1)
            {
               biendem++;
                dataGridView1.Rows[biendem].Selected = true;
            }
            else
            {
               biendem = 0;
                dataGridView1.Rows[biendem].Selected = true;
            }

            string filePath = dataGridView1.Rows[biendem].Cells[1].Value.ToString();
            Chaynhac.URL = filePath;
            Chaynhac.Ctlcontrols.play();
        }
        // Nút lùi
        private void Nprevious_Click(object sender, EventArgs e)
        {
            int biendem = dataGridView1.SelectedRows[0].Index;

            if (biendem > 0)
            {
                biendem--;
            }
            else
            {
                biendem = dataGridView1.Rows.Count - 1;
            }

            dataGridView1.Rows[biendem].Selected = true;

            string filePath = dataGridView1.Rows[biendem].Cells[1].Value.ToString();
            Chaynhac.URL = filePath;
            Chaynhac.Ctlcontrols.play();
        }
        //Thanh âm lượng
        private void amluong_Scroll(object sender, Utilities.BunifuSlider.BunifuHScrollBar.ScrollEventArgs e)
        {
            Chaynhac.settings.volume = amluong.Value;
        }
        // Thanh tua
        private void Tchay_Scroll(object sender, Utilities.BunifuSlider.BunifuHScrollBar.ScrollEventArgs e)
        {
            Chaynhac.Ctlcontrols.currentPosition = Tchay.Value;
        }
        //Bộ đếm để theo dõi tiến trình chạy
        private void timer1_Tick(object sender, EventArgs e)
        {
            Bodemgio.Text = Chaynhac.Ctlcontrols.currentPositionString;
            Tchay.Value = (int)Chaynhac.Ctlcontrols.currentPosition;
        }
        //Nút âm lượng
        private void Mute_Click(object sender, EventArgs e)
        {
            solanbam++;

            if (solanbam % 2 == 0)
            {
                Chaynhac.settings.mute = false;
            }
            else if (solanbam % 2 != 0)
            {
                Chaynhac.settings.mute = true;
            }
        }
        // Cài đặt và giúp đỡ
        private void bunifuButton5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng đang được thử nghiệm", "Cài đặt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bunifuButton6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng đang được thử nghiệm sẽ có trong tương lai hoặc không.", "Giúp đỡ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}