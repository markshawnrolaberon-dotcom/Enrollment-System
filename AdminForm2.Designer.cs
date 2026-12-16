namespace studentenrollment
{
    partial class AdminForm2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm2));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnAccept = new Button();
            btnReject = new Button();
            navigation = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            btnDB = new Button();
            btnStudinfo = new Button();
            dgv = new DataGridView();
            navigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.FromArgb(0, 104, 56);
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAccept.ForeColor = SystemColors.ButtonHighlight;
            btnAccept.Image = (Image)resources.GetObject("btnAccept.Image");
            btnAccept.ImageAlign = ContentAlignment.MiddleLeft;
            btnAccept.Location = new Point(1097, 833);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(146, 38);
            btnAccept.TabIndex = 0;
            btnAccept.TabStop = false;
            btnAccept.Text = "   ACCEPT";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Click += btnAccept_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.Red;
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReject.ForeColor = SystemColors.ButtonHighlight;
            btnReject.Image = (Image)resources.GetObject("btnReject.Image");
            btnReject.ImageAlign = ContentAlignment.MiddleLeft;
            btnReject.Location = new Point(914, 833);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(146, 38);
            btnReject.TabIndex = 1;
            btnReject.TabStop = false;
            btnReject.Text = "   REJECT";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // navigation
            // 
            navigation.BackColor = Color.FromArgb(0, 104, 56);
            navigation.Controls.Add(pictureBox2);
            navigation.Controls.Add(pictureBox1);
            navigation.Controls.Add(btnLogout);
            navigation.Controls.Add(btnDB);
            navigation.Controls.Add(btnStudinfo);
            navigation.Location = new Point(-6, 129);
            navigation.Name = "navigation";
            navigation.Size = new Size(250, 1105);
            navigation.TabIndex = 8;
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
            btnDB.Click += btnDB_Click_1;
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
            dataGridViewCellStyle2.BackColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle = dataGridViewCellStyle2;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(0, 104, 56);
            dgv.Location = new Point(516, 236);
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.SelectionBackColor = Color.White;
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(0, 104, 56);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 62;
            dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.Size = new Size(737, 567);
            dgv.TabIndex = 9;
            dgv.TabStop = false;
           
            // 
            // adminstudentinfo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1498, 934);
            Controls.Add(dgv);
            Controls.Add(navigation);
            Controls.Add(btnReject);
            Controls.Add(btnAccept);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "adminstudentinfo";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Manage Student Information";
            Load += adminstudentinfo_Load;
            navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAccept;
        private Button btnReject;
        private Panel navigation;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btnLogout;
        private Button btnDB;
        private Button btnStudinfo;
        private DataGridView dgv;
    }
}