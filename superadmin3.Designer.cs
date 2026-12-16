namespace studentenrollment
{
    partial class SuperAdmin3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuperAdmin3));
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
            btnedit = new Button();
            lbltotal = new Label();
            lblAslot = new Label();
            btnupdate = new Button();
            lblTslot = new Label();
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
            navigation.TabIndex = 7;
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
            dgv.Location = new Point(385, 484);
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
            dgv.Size = new Size(983, 304);
            dgv.TabIndex = 8;
            dgv.TabStop = false;
            dgv.CellContentClick += dgv_CellContentClick;
            // 
            // btnedit
            // 
            btnedit.BackColor = Color.DodgerBlue;
            btnedit.FlatAppearance.BorderSize = 0;
            btnedit.FlatAppearance.MouseOverBackColor = Color.Cyan;
            btnedit.FlatStyle = FlatStyle.Flat;
            btnedit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnedit.ForeColor = SystemColors.ButtonHighlight;
            btnedit.Image = (Image)resources.GetObject("btnedit.Image");
            btnedit.ImageAlign = ContentAlignment.MiddleLeft;
            btnedit.Location = new Point(1044, 802);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(138, 46);
            btnedit.TabIndex = 10;
            btnedit.TabStop = false;
            btnedit.Text = "  EDIT";
            btnedit.UseVisualStyleBackColor = false;
            btnedit.Click += btnedit_Click;
            // 
            // lbltotal
            // 
            lbltotal.BackColor = Color.Transparent;
            lbltotal.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotal.ForeColor = Color.FromArgb(0, 104, 56);
            lbltotal.Location = new Point(397, 203);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(152, 138);
            lbltotal.TabIndex = 11;
            lbltotal.Text = "0";
            // 
            // lblAslot
            // 
            lblAslot.BackColor = Color.Transparent;
            lblAslot.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAslot.ForeColor = Color.FromArgb(0, 104, 56);
            lblAslot.Location = new Point(1182, 203);
            lblAslot.Name = "lblAslot";
            lblAslot.Size = new Size(216, 138);
            lblAslot.TabIndex = 13;
            lblAslot.Text = "0";
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.FromArgb(0, 104, 56);
            btnupdate.FlatAppearance.BorderSize = 0;
            btnupdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnupdate.FlatStyle = FlatStyle.Flat;
            btnupdate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnupdate.ForeColor = SystemColors.ButtonHighlight;
            btnupdate.Image = (Image)resources.GetObject("btnupdate.Image");
            btnupdate.ImageAlign = ContentAlignment.MiddleLeft;
            btnupdate.Location = new Point(1230, 802);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(138, 46);
            btnupdate.TabIndex = 15;
            btnupdate.TabStop = false;
            btnupdate.Text = "      UPDATE";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // lblTslot
            // 
            lblTslot.BackColor = Color.Transparent;
            lblTslot.Font = new Font("Segoe UI Semibold", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTslot.ForeColor = Color.FromArgb(0, 104, 56);
            lblTslot.Location = new Point(776, 203);
            lblTslot.Name = "lblTslot";
            lblTslot.Size = new Size(216, 138);
            lblTslot.TabIndex = 16;
            lblTslot.Text = "0";
            // 
            // SuperAdmin3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1498, 934);
            Controls.Add(lblTslot);
            Controls.Add(btnupdate);
            Controls.Add(lblAslot);
            Controls.Add(lbltotal);
            Controls.Add(btnedit);
            Controls.Add(dgv);
            Controls.Add(navigation);
            DoubleBuffered = true;
            Name = "SuperAdmin3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Super Admin  Manage Course Slot";
            Load += superadmin3_Load;
            navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel navigation;
        private Button btnslot;
        private Button btnLogout;
        private Button btnDB;
        private Button btnStudinfo;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private DataGridView dgv;
        private Button btnupdate;
        private Button btnedit;
        private Label lbltotal;
        private Label lvlpen;
        private Label lblAslot;
        private Label lblTslot;
    }
}