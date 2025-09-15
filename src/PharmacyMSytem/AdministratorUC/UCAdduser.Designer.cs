
namespace PharmacyMSytem.AdministratorUC
{
    partial class UCAdduser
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCAdduser));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.userrole = new Guna.UI.WinForms.GunaComboBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtmobileno = new System.Windows.Forms.TextBox();
            this.emailaddress = new System.Windows.Forms.TextBox();
            this.txtdob = new Guna.UI.WinForms.GunaDateTimePicker();
            this.signup = new Guna.UI.WinForms.GunaAdvenceButton();
            this.reset = new Guna.UI.WinForms.GunaAdvenceButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gunaElipse1 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtusername = new System.Windows.Forms.TextBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Britannic Bold", 22.2F);
            this.label1.Location = new System.Drawing.Point(24, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(166, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add User";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(112, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "User Role";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(112, 268);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(113, 487);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mobile no";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(611, 154);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(169, 29);
            this.label6.TabIndex = 5;
            this.label6.Text = "Email Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(611, 268);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 29);
            this.label7.TabIndex = 6;
            this.label7.Text = "Username";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(113, 374);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(207, 29);
            this.label8.TabIndex = 7;
            this.label8.Text = "DOB(date of birth)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(611, 374);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 29);
            this.label3.TabIndex = 8;
            this.label3.Text = "Password";
            // 
            // userrole
            // 
            this.userrole.BackColor = System.Drawing.Color.Transparent;
            this.userrole.BaseColor = System.Drawing.Color.White;
            this.userrole.BorderColor = System.Drawing.Color.Silver;
            this.userrole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.userrole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.userrole.FocusedColor = System.Drawing.Color.Empty;
            this.userrole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.userrole.ForeColor = System.Drawing.Color.Black;
            this.userrole.FormattingEnabled = true;
            this.userrole.Items.AddRange(new object[] {
            "Administrator",
            "Pharmacist"});
            this.userrole.Location = new System.Drawing.Point(152, 191);
            this.userrole.Name = "userrole";
            this.userrole.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.userrole.OnHoverItemForeColor = System.Drawing.Color.White;
            this.userrole.Size = new System.Drawing.Size(223, 31);
            this.userrole.TabIndex = 9;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(152, 319);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(223, 22);
            this.txtname.TabIndex = 10;
            // 
            // txtmobileno
            // 
            this.txtmobileno.Location = new System.Drawing.Point(152, 531);
            this.txtmobileno.Name = "txtmobileno";
            this.txtmobileno.Size = new System.Drawing.Size(223, 22);
            this.txtmobileno.TabIndex = 11;
            // 
            // emailaddress
            // 
            this.emailaddress.Location = new System.Drawing.Point(655, 196);
            this.emailaddress.Name = "emailaddress";
            this.emailaddress.Size = new System.Drawing.Size(223, 22);
            this.emailaddress.TabIndex = 12;
            this.emailaddress.TextChanged += new System.EventHandler(this.emailaddress_TextChanged);
            // 
            // txtdob
            // 
            this.txtdob.BaseColor = System.Drawing.Color.White;
            this.txtdob.BorderColor = System.Drawing.Color.Silver;
            this.txtdob.CustomFormat = null;
            this.txtdob.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.txtdob.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtdob.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtdob.ForeColor = System.Drawing.Color.Black;
            this.txtdob.Location = new System.Drawing.Point(152, 419);
            this.txtdob.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.txtdob.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.txtdob.Name = "txtdob";
            this.txtdob.OnHoverBaseColor = System.Drawing.Color.White;
            this.txtdob.OnHoverBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtdob.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtdob.OnPressedColor = System.Drawing.Color.Black;
            this.txtdob.Size = new System.Drawing.Size(223, 30);
            this.txtdob.TabIndex = 15;
            this.txtdob.Text = "18 July 2023";
            this.txtdob.Value = new System.DateTime(2023, 7, 18, 10, 21, 34, 502);
            // 
            // signup
            // 
            this.signup.AnimationHoverSpeed = 0.07F;
            this.signup.AnimationSpeed = 0.03F;
            this.signup.BackColor = System.Drawing.Color.Transparent;
            this.signup.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.signup.BorderColor = System.Drawing.Color.Black;
            this.signup.CheckedBaseColor = System.Drawing.Color.Gray;
            this.signup.CheckedBorderColor = System.Drawing.Color.Black;
            this.signup.CheckedForeColor = System.Drawing.Color.White;
            this.signup.CheckedImage = ((System.Drawing.Image)(resources.GetObject("signup.CheckedImage")));
            this.signup.CheckedLineColor = System.Drawing.Color.DimGray;
            this.signup.DialogResult = System.Windows.Forms.DialogResult.None;
            this.signup.FocusedColor = System.Drawing.Color.Empty;
            this.signup.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup.ForeColor = System.Drawing.Color.Black;
            this.signup.Image = ((System.Drawing.Image)(resources.GetObject("signup.Image")));
            this.signup.ImageSize = new System.Drawing.Size(25, 25);
            this.signup.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.signup.Location = new System.Drawing.Point(554, 526);
            this.signup.Name = "signup";
            this.signup.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.signup.OnHoverBorderColor = System.Drawing.Color.Black;
            this.signup.OnHoverForeColor = System.Drawing.Color.White;
            this.signup.OnHoverImage = null;
            this.signup.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.signup.OnPressedColor = System.Drawing.Color.Black;
            this.signup.Radius = 16;
            this.signup.Size = new System.Drawing.Size(180, 42);
            this.signup.TabIndex = 16;
            this.signup.Text = "Sign Up";
            this.signup.Click += new System.EventHandler(this.signup_Click);
            // 
            // reset
            // 
            this.reset.AnimationHoverSpeed = 0.07F;
            this.reset.AnimationSpeed = 0.03F;
            this.reset.BackColor = System.Drawing.Color.Transparent;
            this.reset.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.reset.BorderColor = System.Drawing.Color.Black;
            this.reset.CheckedBaseColor = System.Drawing.Color.Gray;
            this.reset.CheckedBorderColor = System.Drawing.Color.Black;
            this.reset.CheckedForeColor = System.Drawing.Color.White;
            this.reset.CheckedImage = ((System.Drawing.Image)(resources.GetObject("reset.CheckedImage")));
            this.reset.CheckedLineColor = System.Drawing.Color.DimGray;
            this.reset.DialogResult = System.Windows.Forms.DialogResult.None;
            this.reset.FocusedColor = System.Drawing.Color.Empty;
            this.reset.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.reset.ForeColor = System.Drawing.Color.Black;
            this.reset.Image = ((System.Drawing.Image)(resources.GetObject("reset.Image")));
            this.reset.ImageSize = new System.Drawing.Size(25, 25);
            this.reset.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.reset.Location = new System.Drawing.Point(799, 526);
            this.reset.Name = "reset";
            this.reset.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.reset.OnHoverBorderColor = System.Drawing.Color.Black;
            this.reset.OnHoverForeColor = System.Drawing.Color.White;
            this.reset.OnHoverImage = null;
            this.reset.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.reset.OnPressedColor = System.Drawing.Color.Black;
            this.reset.Radius = 16;
            this.reset.Size = new System.Drawing.Size(180, 42);
            this.reset.TabIndex = 17;
            this.reset.Text = "Reset";
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Location = new System.Drawing.Point(487, 39);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(7, 575);
            this.panel1.TabIndex = 18;
            // 
            // gunaElipse1
            // 
            this.gunaElipse1.TargetControl = this;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtusername
            // 
            this.txtusername.Location = new System.Drawing.Point(655, 319);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(223, 22);
            this.txtusername.TabIndex = 20;
            // 
            // txtpassword
            // 
            this.txtpassword.Location = new System.Drawing.Point(655, 427);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(223, 22);
            this.txtpassword.TabIndex = 21;
            // 
            // UCAdduser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.txtusername);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.reset);
            this.Controls.Add(this.signup);
            this.Controls.Add(this.txtdob);
            this.Controls.Add(this.emailaddress);
            this.Controls.Add(this.txtmobileno);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.userrole);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "UCAdduser";
            this.Size = new System.Drawing.Size(1105, 768);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private Guna.UI.WinForms.GunaComboBox userrole;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtmobileno;
        private System.Windows.Forms.TextBox emailaddress;
        private Guna.UI.WinForms.GunaDateTimePicker txtdob;
        private Guna.UI.WinForms.GunaAdvenceButton signup;
        private Guna.UI.WinForms.GunaAdvenceButton reset;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaElipse gunaElipse1;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtpassword;
    }
}
