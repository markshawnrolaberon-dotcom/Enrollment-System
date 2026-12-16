namespace studentenrollment
{
    partial class AdminForm1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm1));
            dataGridView1 = new DataGridView();
            btnDB = new Button();
            btnStudinfo = new Button();
            navigation = new Panel();
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            pictureBox2 = new PictureBox();
            btndelete = new Button();
            btnview = new Button();
            lbltotal = new Label();
            lvlpen = new Label();
            lvlacc = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            navigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(128, 255, 128);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(0, 104, 56);
            dataGridView1.Location = new Point(385, 491);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(128, 255, 128);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.ScrollBars = ScrollBars.Vertical;
            dataGridView1.Size = new Size(983, 281);
            dataGridView1.TabIndex = 0;
            dataGridView1.TabStop = false;
            // 
            // btnDB
            // 
            btnDB.BackColor = Color.FromArgb(0, 104, 56);
            btnDB.BackgroundImageLayout = ImageLayout.Zoom;
            btnDB.FlatAppearance.BorderSize = 0;
            btnDB.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnDB.FlatStyle = FlatStyle.Flat;
            btnDB.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDB.ForeColor = SystemColors.ButtonHighlight;
            btnDB.Image = (Image)resources.GetObject("btnDB.Image");
            btnDB.ImageAlign = ContentAlignment.MiddleLeft;
            btnDB.Location = new Point(4, 226);
            btnDB.Name = "btnDB";
            btnDB.Size = new Size(246, 75);
            btnDB.TabIndex = 1;
            btnDB.TabStop = false;
            btnDB.Text = "        DASHBOARD";
            btnDB.UseVisualStyleBackColor = false;
            btnDB.Click += btnDB_Click;
            // 
            // btnStudinfo
            // 
            btnStudinfo.BackColor = Color.FromArgb(0, 104, 56);
            btnStudinfo.FlatAppearance.BorderSize = 0;
            btnStudinfo.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnStudinfo.FlatStyle = FlatStyle.Flat;
            btnStudinfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudinfo.ForeColor = SystemColors.ButtonHighlight;
            btnStudinfo.Image = (Image)resources.GetObject("btnStudinfo.Image");
            btnStudinfo.ImageAlign = ContentAlignment.MiddleLeft;
            btnStudinfo.Location = new Point(4, 307);
            btnStudinfo.Name = "btnStudinfo";
            btnStudinfo.Size = new Size(244, 75);
            btnStudinfo.TabIndex = 2;
            btnStudinfo.TabStop = false;
            btnStudinfo.Text = "           STUDENT INFO.";
            btnStudinfo.UseVisualStyleBackColor = false;
            btnStudinfo.Click += btnStudinfo_Click;
            // 
            // navigation
            // 
            navigation.BackColor = Color.FromArgb(0, 104, 56);
            navigation.Controls.Add(pictureBox1);
            navigation.Controls.Add(btnLogout);
            navigation.Controls.Add(btnDB);
            navigation.Controls.Add(btnStudinfo);
            navigation.Controls.Add(pictureBox2);
            navigation.Location = new Point(-6, 129);
            navigation.Name = "navigation";
            navigation.Size = new Size(250, 1105);
            navigation.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(18, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 220);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(0, 104, 56);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 388);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 75);
            btnLogout.TabIndex = 3;
            btnLogout.TabStop = false;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-84, 482);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(334, 395);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.Red;
            btndelete.FlatAppearance.BorderSize = 0;
            btndelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btndelete.FlatStyle = FlatStyle.Flat;
            btndelete.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndelete.ForeColor = SystemColors.ButtonHighlight;
            btndelete.Image = (Image)resources.GetObject("btndelete.Image");
            btndelete.ImageAlign = ContentAlignment.MiddleLeft;
            btndelete.Location = new Point(1044, 802);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(138, 46);
            btndelete.TabIndex = 4;
            btndelete.TabStop = false;
            btndelete.Text = "    DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnview
            // 
            btnview.BackColor = Color.FromArgb(0, 104, 56);
            btnview.FlatAppearance.BorderSize = 0;
            btnview.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnview.FlatStyle = FlatStyle.Flat;
            btnview.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnview.ForeColor = SystemColors.ButtonHighlight;
            btnview.Image = (Image)resources.GetObject("btnview.Image");
            btnview.ImageAlign = ContentAlignment.MiddleLeft;
            btnview.Location = new Point(1230, 802);
            btnview.Name = "btnview";
            btnview.Size = new Size(138, 46);
            btnview.TabIndex = 3;
            btnview.TabStop = false;
            btnview.Text = "   VIEW";
            btnview.UseVisualStyleBackColor = false;
            btnview.Click += btnview_Click;
            // 
            // lbltotal
            // 
            lbltotal.BackColor = Color.Transparent;
            lbltotal.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotal.ForeColor = Color.FromArgb(0, 104, 56);
            lbltotal.Location = new Point(416, 203);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(102, 138);
            lbltotal.TabIndex = 6;
            lbltotal.Text = "0";
            // 
            // lvlpen
            // 
            lvlpen.BackColor = Color.Transparent;
            lvlpen.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvlpen.ForeColor = Color.FromArgb(0, 104, 56);
            lvlpen.Location = new Point(826, 203);
            lvlpen.Name = "lvlpen";
            lvlpen.Size = new Size(102, 138);
            lvlpen.TabIndex = 7;
            lvlpen.Text = "0";
            // 
            // lvlacc
            // 
            lvlacc.BackColor = Color.Transparent;
            lvlacc.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvlacc.ForeColor = Color.FromArgb(0, 104, 56);
            lvlacc.Location = new Point(1232, 203);
            lvlacc.Name = "lvlacc";
            lvlacc.Size = new Size(102, 138);
            lvlacc.TabIndex = 8;
            lvlacc.Text = "0";
            // 
            // AdminForm1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1498, 934);
            Controls.Add(lvlacc);
            Controls.Add(lvlpen);
            Controls.Add(lbltotal);
            Controls.Add(dataGridView1);
            Controls.Add(navigation);
            Controls.Add(btndelete);
            Controls.Add(btnview);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "AdminForm1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            Load += admin1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnDB;
        private Button btnStudinfo;
        private Panel navigation;
        private Button btndelete;
        private Button btnview;
        private Button btnLogout;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label lbltotal;
        private Label lvlpen;
        private Label lvlacc;
    }
}