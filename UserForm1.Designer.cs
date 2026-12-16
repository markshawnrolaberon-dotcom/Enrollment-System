namespace studentenrollment
{
    partial class UserForm1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm1));
            btnsubmit = new Button();
            txtfn = new TextBox();
            txtdate = new TextBox();
            txtcontact = new TextBox();
            txtplace = new TextBox();
            txtstatus = new TextBox();
            txtgender = new TextBox();
            txtcship = new TextBox();
            txtelem = new TextBox();
            txtshs = new TextBox();
            txtjhs = new TextBox();
            txtyr1 = new TextBox();
            txtyr3 = new TextBox();
            txtyr2 = new TextBox();
            txtaddress = new TextBox();
            btnlogout = new Button();
            SuspendLayout();
            // 
            // btnsubmit
            // 
            btnsubmit.BackColor = Color.FromArgb(0, 104, 56);
            btnsubmit.FlatAppearance.BorderSize = 0;
            btnsubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            btnsubmit.FlatStyle = FlatStyle.Flat;
            btnsubmit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsubmit.ForeColor = SystemColors.ButtonHighlight;
            btnsubmit.ImageAlign = ContentAlignment.MiddleLeft;
            btnsubmit.Location = new Point(590, 776);
            btnsubmit.Name = "btnsubmit";
            btnsubmit.Size = new Size(346, 40);
            btnsubmit.TabIndex = 1;
            btnsubmit.TabStop = false;
            btnsubmit.Text = "SUBMIT";
            btnsubmit.UseVisualStyleBackColor = false;
            btnsubmit.Click += btnsubmit_Click;
            // 
            // txtfn
            // 
            txtfn.BorderStyle = BorderStyle.None;
            txtfn.Cursor = Cursors.IBeam;
            txtfn.ForeColor = Color.FromArgb(0, 104, 56);
            txtfn.Location = new Point(452, 272);
            txtfn.Margin = new Padding(5);
            txtfn.Name = "txtfn";
            txtfn.PlaceholderText = " Last Name, First Name, Middle Name";
            txtfn.Size = new Size(656, 24);
            txtfn.TabIndex = 3;
            txtfn.TabStop = false;
            // 
            // txtdate
            // 
            txtdate.BorderStyle = BorderStyle.None;
            txtdate.ForeColor = Color.FromArgb(0, 104, 56);
            txtdate.Location = new Point(490, 364);
            txtdate.Name = "txtdate";
            txtdate.PlaceholderText = " MM-DD-YYYY";
            txtdate.Size = new Size(232, 24);
            txtdate.TabIndex = 4;
            txtdate.TabStop = false;
            // 
            // txtcontact
            // 
            txtcontact.BorderStyle = BorderStyle.None;
            txtcontact.ForeColor = Color.FromArgb(0, 104, 56);
            txtcontact.Location = new Point(479, 409);
            txtcontact.Name = "txtcontact";
            txtcontact.PlaceholderText = " 09XX-XXX-XXXX";
            txtcontact.Size = new Size(243, 24);
            txtcontact.TabIndex = 5;
            txtcontact.TabStop = false;
            // 
            // txtplace
            // 
            txtplace.BorderStyle = BorderStyle.None;
            txtplace.ForeColor = Color.FromArgb(0, 104, 56);
            txtplace.Location = new Point(953, 364);
            txtplace.Name = "txtplace";
            txtplace.PlaceholderText = "City / Province";
            txtplace.Size = new Size(212, 24);
            txtplace.TabIndex = 6;
            txtplace.TabStop = false;
            // 
            // txtstatus
            // 
            txtstatus.BorderStyle = BorderStyle.None;
            txtstatus.ForeColor = Color.FromArgb(0, 104, 56);
            txtstatus.Location = new Point(419, 455);
            txtstatus.Name = "txtstatus";
            txtstatus.PlaceholderText = "Single / Married / Other";
            txtstatus.Size = new Size(252, 24);
            txtstatus.TabIndex = 7;
            txtstatus.TabStop = false;
            // 
            // txtgender
            // 
            txtgender.BorderStyle = BorderStyle.None;
            txtgender.ForeColor = Color.FromArgb(0, 104, 56);
            txtgender.Location = new Point(880, 410);
            txtgender.Name = "txtgender";
            txtgender.PlaceholderText = "Male / Female / Other";
            txtgender.Size = new Size(239, 24);
            txtgender.TabIndex = 8;
            txtgender.TabStop = false;
            // 
            // txtcship
            // 
            txtcship.BorderStyle = BorderStyle.None;
            txtcship.ForeColor = Color.FromArgb(0, 104, 56);
            txtcship.Location = new Point(933, 456);
            txtcship.Name = "txtcship";
            txtcship.PlaceholderText = "Filipino / Other";
            txtcship.Size = new Size(264, 24);
            txtcship.TabIndex = 9;
            txtcship.TabStop = false;
            // 
            // txtelem
            // 
            txtelem.BorderStyle = BorderStyle.None;
            txtelem.ForeColor = Color.FromArgb(0, 104, 56);
            txtelem.Location = new Point(470, 618);
            txtelem.Name = "txtelem";
            txtelem.PlaceholderText = "School Name";
            txtelem.Size = new Size(359, 24);
            txtelem.TabIndex = 18;
            txtelem.TabStop = false;
            // 
            // txtshs
            // 
            txtshs.BorderStyle = BorderStyle.None;
            txtshs.ForeColor = Color.FromArgb(0, 104, 56);
            txtshs.Location = new Point(470, 712);
            txtshs.Name = "txtshs";
            txtshs.PlaceholderText = "School Name";
            txtshs.Size = new Size(359, 24);
            txtshs.TabIndex = 19;
            txtshs.TabStop = false;
            // 
            // txtjhs
            // 
            txtjhs.BorderStyle = BorderStyle.None;
            txtjhs.ForeColor = Color.FromArgb(0, 104, 56);
            txtjhs.Location = new Point(470, 666);
            txtjhs.Name = "txtjhs";
            txtjhs.PlaceholderText = "School Name";
            txtjhs.Size = new Size(359, 24);
            txtjhs.TabIndex = 20;
            txtjhs.TabStop = false;
            // 
            // txtyr1
            // 
            txtyr1.BorderStyle = BorderStyle.None;
            txtyr1.ForeColor = Color.FromArgb(0, 104, 56);
            txtyr1.Location = new Point(1047, 617);
            txtyr1.Name = "txtyr1";
            txtyr1.PlaceholderText = "YYYY";
            txtyr1.Size = new Size(108, 24);
            txtyr1.TabIndex = 27;
            txtyr1.TabStop = false;
            // 
            // txtyr3
            // 
            txtyr3.BorderStyle = BorderStyle.None;
            txtyr3.ForeColor = Color.FromArgb(0, 104, 56);
            txtyr3.Location = new Point(1047, 712);
            txtyr3.Name = "txtyr3";
            txtyr3.PlaceholderText = "YYYY";
            txtyr3.Size = new Size(108, 24);
            txtyr3.TabIndex = 28;
            txtyr3.TabStop = false;
            // 
            // txtyr2
            // 
            txtyr2.BorderStyle = BorderStyle.None;
            txtyr2.ForeColor = Color.FromArgb(0, 104, 56);
            txtyr2.Location = new Point(1047, 666);
            txtyr2.Name = "txtyr2";
            txtyr2.PlaceholderText = "YYYY";
            txtyr2.Size = new Size(108, 24);
            txtyr2.TabIndex = 29;
            txtyr2.TabStop = false;
            // 
            // txtaddress
            // 
            txtaddress.BorderStyle = BorderStyle.None;
            txtaddress.ForeColor = Color.FromArgb(0, 104, 56);
            txtaddress.Location = new Point(490, 317);
            txtaddress.Name = "txtaddress";
            txtaddress.PlaceholderText = " House No, Street, Barangay, City, Province";
            txtaddress.Size = new Size(656, 24);
            txtaddress.TabIndex = 31;
            txtaddress.TabStop = false;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.Red;
            btnlogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btnlogout.FlatStyle = FlatStyle.Flat;
            btnlogout.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogout.ForeColor = SystemColors.ButtonHighlight;
            btnlogout.Image = (Image)resources.GetObject("btnlogout.Image");
            btnlogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnlogout.Location = new Point(20, 847);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(124, 35);
            btnlogout.TabIndex = 58;
            btnlogout.TabStop = false;
            btnlogout.Text = "       LOGOUT";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // UserForm1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1498, 914);
            Controls.Add(btnlogout);
            Controls.Add(txtaddress);
            Controls.Add(txtyr2);
            Controls.Add(txtyr3);
            Controls.Add(txtyr1);
            Controls.Add(txtjhs);
            Controls.Add(txtshs);
            Controls.Add(txtelem);
            Controls.Add(txtcship);
            Controls.Add(txtgender);
            Controls.Add(txtstatus);
            Controls.Add(txtplace);
            Controls.Add(txtcontact);
            Controls.Add(txtdate);
            Controls.Add(txtfn);
            Controls.Add(btnsubmit);
            DoubleBuffered = true;
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "UserForm1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Information";
            Load += UserForm1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnsubmit;
        private TextBox txtfn;
        private TextBox txtdate;
        private TextBox txtcontact;
        private TextBox txtplace;
        private TextBox txtstatus;
        private TextBox txtgender;
        private TextBox txtcship;
        private TextBox txtelem;
        private TextBox txtshs;
        private TextBox txtjhs;
        private TextBox txtyr1;
        private TextBox txtyr3;
        private TextBox txtyr2;
        private TextBox txtaddress;
        private Button btnlogout;
    }
}