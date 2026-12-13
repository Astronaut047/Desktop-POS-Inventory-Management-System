namespace CafePOS_Project.Forms
{
    partial class RegisterForm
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
            txtRegName = new MaterialSkin.Controls.MaterialTextBox2();
            txtRegPhone = new MaterialSkin.Controls.MaterialTextBox2();
            txtRegEmail = new MaterialSkin.Controls.MaterialTextBox2();
            btnSubmitReg = new MaterialSkin.Controls.MaterialButton();
            SuspendLayout();
            // 
            // txtRegName
            // 
            txtRegName.AnimateReadOnly = false;
            txtRegName.BackgroundImageLayout = ImageLayout.None;
            txtRegName.CharacterCasing = CharacterCasing.Normal;
            txtRegName.Depth = 0;
            txtRegName.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRegName.HideSelection = true;
            txtRegName.Hint = "ชื่อ - นามสกุล";
            txtRegName.LeadingIcon = null;
            txtRegName.Location = new Point(55, 93);
            txtRegName.MaxLength = 32767;
            txtRegName.MouseState = MaterialSkin.MouseState.OUT;
            txtRegName.Name = "txtRegName";
            txtRegName.PasswordChar = '\0';
            txtRegName.PrefixSuffixText = null;
            txtRegName.ReadOnly = false;
            txtRegName.RightToLeft = RightToLeft.No;
            txtRegName.SelectedText = "";
            txtRegName.SelectionLength = 0;
            txtRegName.SelectionStart = 0;
            txtRegName.ShortcutsEnabled = true;
            txtRegName.Size = new Size(250, 48);
            txtRegName.TabIndex = 0;
            txtRegName.TabStop = false;
            txtRegName.TextAlign = HorizontalAlignment.Left;
            txtRegName.TrailingIcon = null;
            txtRegName.UseSystemPasswordChar = false;
            // 
            // txtRegPhone
            // 
            txtRegPhone.AnimateReadOnly = false;
            txtRegPhone.BackgroundImageLayout = ImageLayout.None;
            txtRegPhone.CharacterCasing = CharacterCasing.Normal;
            txtRegPhone.Depth = 0;
            txtRegPhone.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRegPhone.HideSelection = true;
            txtRegPhone.Hint = "เบอร์โทรศัพท์ (ใช้เป็นรหัสสมาชิก)";
            txtRegPhone.LeadingIcon = null;
            txtRegPhone.Location = new Point(55, 174);
            txtRegPhone.MaxLength = 32767;
            txtRegPhone.MouseState = MaterialSkin.MouseState.OUT;
            txtRegPhone.Name = "txtRegPhone";
            txtRegPhone.PasswordChar = '\0';
            txtRegPhone.PrefixSuffixText = null;
            txtRegPhone.ReadOnly = false;
            txtRegPhone.RightToLeft = RightToLeft.No;
            txtRegPhone.SelectedText = "";
            txtRegPhone.SelectionLength = 0;
            txtRegPhone.SelectionStart = 0;
            txtRegPhone.ShortcutsEnabled = true;
            txtRegPhone.Size = new Size(250, 48);
            txtRegPhone.TabIndex = 1;
            txtRegPhone.TabStop = false;
            txtRegPhone.TextAlign = HorizontalAlignment.Left;
            txtRegPhone.TrailingIcon = null;
            txtRegPhone.UseSystemPasswordChar = false;
            // 
            // txtRegEmail
            // 
            txtRegEmail.AnimateReadOnly = false;
            txtRegEmail.BackgroundImageLayout = ImageLayout.None;
            txtRegEmail.CharacterCasing = CharacterCasing.Normal;
            txtRegEmail.Depth = 0;
            txtRegEmail.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRegEmail.HideSelection = true;
            txtRegEmail.Hint = "อีเมล (ไม่บังคับ)";
            txtRegEmail.LeadingIcon = null;
            txtRegEmail.Location = new Point(55, 258);
            txtRegEmail.MaxLength = 32767;
            txtRegEmail.MouseState = MaterialSkin.MouseState.OUT;
            txtRegEmail.Name = "txtRegEmail";
            txtRegEmail.PasswordChar = '\0';
            txtRegEmail.PrefixSuffixText = null;
            txtRegEmail.ReadOnly = false;
            txtRegEmail.RightToLeft = RightToLeft.No;
            txtRegEmail.SelectedText = "";
            txtRegEmail.SelectionLength = 0;
            txtRegEmail.SelectionStart = 0;
            txtRegEmail.ShortcutsEnabled = true;
            txtRegEmail.Size = new Size(250, 48);
            txtRegEmail.TabIndex = 2;
            txtRegEmail.TabStop = false;
            txtRegEmail.TextAlign = HorizontalAlignment.Left;
            txtRegEmail.TrailingIcon = null;
            txtRegEmail.UseSystemPasswordChar = false;
            // 
            // btnSubmitReg
            // 
            btnSubmitReg.AutoSize = false;
            btnSubmitReg.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSubmitReg.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSubmitReg.Depth = 0;
            btnSubmitReg.HighEmphasis = true;
            btnSubmitReg.Icon = null;
            btnSubmitReg.Location = new Point(89, 347);
            btnSubmitReg.Margin = new Padding(4, 6, 4, 6);
            btnSubmitReg.MouseState = MaterialSkin.MouseState.HOVER;
            btnSubmitReg.Name = "btnSubmitReg";
            btnSubmitReg.NoAccentTextColor = Color.Empty;
            btnSubmitReg.Size = new Size(171, 36);
            btnSubmitReg.TabIndex = 3;
            btnSubmitReg.Text = "ยืนยันการสมัครสมาชิก";
            btnSubmitReg.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSubmitReg.UseAccentColor = false;
            btnSubmitReg.UseVisualStyleBackColor = true;
            btnSubmitReg.Click += btnSubmitReg_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(372, 699);
            Controls.Add(btnSubmitReg);
            Controls.Add(txtRegEmail);
            Controls.Add(txtRegPhone);
            Controls.Add(txtRegName);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "RegisterForm";
            Padding = new Padding(4, 90, 4, 4);
            Text = "RegisterForm";
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin.Controls.MaterialTextBox2 txtRegName;
        private MaterialSkin.Controls.MaterialTextBox2 txtRegPhone;
        private MaterialSkin.Controls.MaterialTextBox2 txtRegEmail;
        private MaterialSkin.Controls.MaterialButton btnSubmitReg;
    }
}