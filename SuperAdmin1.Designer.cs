namespace studentenrollment
{
    partial class SuperAdmin1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuperAdmin1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            navigation = new Panel();
            btnslot = new Button();
            btnLogout = new Button();
            btnDB = new Button();
            btnStudinfo = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            dgv = new DataGridView();
            btnview = new Button();
            btndelete = new Button();
            lbltotal = new Label();
            lvlpen = new Label();
            lvlacc = new Label();
            navigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // navigation
            // 
            navigation.BackColor = Color.FromArgb(0, 104, 56);
            navigation.Controls.Add(btnslot);
            navigation.Controls.Add(btnLogout);
            navigation.Controls.Add(btnDB);
            navigation.Controls.Add(btnStudinfo);
            navigation.Controls.Add(pictureBox2);
            navigation.Controls.Add(pictureBox1);
            navigation.Location = new Point(-6, 129);
            navigation.Name = "navigation";
            navigation.Size = new Size(250, 1105);
            navigation.TabIndex = 6;
            // 
            // btnslot
            // 
            btnslot.BackColor = Color.FromArgb(0, 104, 56);
            btnslot.BackgroundImageLayout = ImageLayout.Zoom;
            btnslot.FlatAppearance.BorderSize = 0;
            btnslot.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnslot.FlatStyle = FlatStyle.Flat;
            btnslot.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnslot.ForeColor = SystemColors.ButtonHighlight;
            btnslot.Image = (Image)resources.GetObject("btnslot.Image");
            btnslot.ImageAlign = ContentAlignment.MiddleLeft;
            btnslot.Location = new Point(3, 388);
            btnslot.Name = "btnslot";
            btnslot.Size = new Size(246, 75);
            btnslot.TabIndex = 10;
            btnslot.TabStop = false;
            btnslot.Text = "        COURSE SLOT";
            btnslot.UseVisualStyleBackColor = false;
            btnslot.Click += btnslot_Click_1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Transparent;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(3, 469);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(250, 75);
            btnLogout.TabIndex = 3;
            btnLogout.TabStop = false;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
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
            btnDB.Location = new Point(3, 226);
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
            btnStudinfo.Location = new Point(3, 307);
            btnStudinfo.Name = "btnStudinfo";
            btnStudinfo.Size = new Size(244, 75);
            btnStudinfo.TabIndex = 2;
            btnStudinfo.TabStop = false;
            btnStudinfo.Text = "           STUDENT INFO.";
            btnStudinfo.UseVisualStyleBackColor = false;
            btnStudinfo.Click += btnStudinfo_Click;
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
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = SystemColors.ButtonHighlight;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(128, 255, 128);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle = dataGridViewCellStyle2;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(0, 104, 56);
            dgv.Location = new Point(385, 491);
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(128, 255, 128);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 62;
            dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.Size = new Size(983, 281);
            dgv.TabIndex = 7;
            dgv.TabStop = false;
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
            btnview.TabIndex = 8;
            btnview.TabStop = false;
            btnview.Text = "   VIEW";
            btnview.UseVisualStyleBackColor = false;
            btnview.Click += btnview_Click;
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
            btndelete.TabIndex = 9;
            btndelete.TabStop = false;
            btndelete.Text = "    DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // lbltotal
            // 
            lbltotal.BackColor = Color.Transparent;
            lbltotal.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotal.ForeColor = Color.FromArgb(0, 104, 56);
            lbltotal.Location = new Point(416, 203);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(102, 138);
            lbltotal.TabIndex = 10;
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
            lvlpen.TabIndex = 11;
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
            lvlacc.TabIndex = 12;
            lvlacc.Text = "0";
            // 
            // SuperAdmin1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1498, 934);
            Controls.Add(lvlacc);
            Controls.Add(lvlpen);
            Controls.Add(lbltotal);
            Controls.Add(btndelete);
            Controls.Add(btnview);
            Controls.Add(dgv);
            Controls.Add(navigation);
            DoubleBuffered = true;
            Name = "SuperAdmin1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Super Admin Dashboard";
            Load += superadmin_Load;
            navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel navigation;
        private PictureBox pictureBox1;
        private Button btnLogout;
        private Button btnDB;
        private Button btnStudinfo;
        private DataGridView dgv;
        private Button btnview;
        private Button btndelete;
        private Button btnslot;
        private PictureBox pictureBox2;
        private Label lbltotal;
        private Label lvlpen;
        private Label lvlacc;
    }
}