namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelName = new System.Windows.Forms.Label();
            this.labelSurname = new System.Windows.Forms.Label();
            this.labelDob = new System.Windows.Forms.Label();
            this.labelGender = new System.Windows.Forms.Label();
            this.labelGroup = new System.Windows.Forms.Label();
            this.labelCourse = new System.Windows.Forms.Label();

            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxSurname = new System.Windows.Forms.TextBox();
            this.textBoxGroup = new System.Windows.Forms.TextBox();
            this.textBoxCourse = new System.Windows.Forms.TextBox();

            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.numMonth = new System.Windows.Forms.NumericUpDown();
            this.numDay = new System.Windows.Forms.NumericUpDown();

            this.radioMale = new System.Windows.Forms.RadioButton();
            this.radioFemale = new System.Windows.Forms.RadioButton();

            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.textBoxOutput = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDay)).BeginInit();
            this.SuspendLayout();

            // === LABELS ===
            this.labelName.Text = "Ім’я:";
            this.labelName.Location = new System.Drawing.Point(30, 30);

            this.labelSurname.Text = "Прізвище:";
            this.labelSurname.Location = new System.Drawing.Point(30, 70);

            this.labelDob.Text = "Дата народження:";
            this.labelDob.Location = new System.Drawing.Point(30, 110);

            this.labelGender.Text = "Стать:";
            this.labelGender.Location = new System.Drawing.Point(30, 150);

            this.labelGroup.Text = "Група:";
            this.labelGroup.Location = new System.Drawing.Point(30, 190);

            this.labelCourse.Text = "Курс:";
            this.labelCourse.Location = new System.Drawing.Point(30, 230);

            // === TEXTBOXES ===
            this.textBoxName.Location = new System.Drawing.Point(150, 30);
            this.textBoxSurname.Location = new System.Drawing.Point(150, 70);

            this.textBoxGroup.Location = new System.Drawing.Point(150, 190);
            this.textBoxCourse.Location = new System.Drawing.Point(150, 230);

            // === NUMERIC CONTROLS ===
            this.numYear.Location = new System.Drawing.Point(180, 110);
            this.numYear.Minimum = 1900;
            this.numYear.Maximum = 2100;
            this.numYear.Value = 2000;

            this.numMonth.Location = new System.Drawing.Point(260, 110);
            this.numMonth.Minimum = 1;
            this.numMonth.Maximum = 12;

            this.numDay.Location = new System.Drawing.Point(330, 110);
            this.numDay.Minimum = 1;
            this.numDay.Maximum = 31;

            // === RADIO BUTTONS ===
            this.radioMale.Text = "Чоловіча";
            this.radioMale.Location = new System.Drawing.Point(150, 150);

            this.radioFemale.Text = "Жіноча";
            this.radioFemale.Location = new System.Drawing.Point(250, 150);

            // === BUTTONS ===
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(50, 270);
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);

            this.buttonClose.Text = "Закрити";
            this.buttonClose.Location = new System.Drawing.Point(150, 270);
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);

            // === OUTPUT ===
            this.textBoxOutput.Location = new System.Drawing.Point(30, 320);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Size = new System.Drawing.Size(350, 150);

            // === FORM ===
            this.ClientSize = new System.Drawing.Size(420, 500);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelSurname);
            this.Controls.Add(this.labelDob);
            this.Controls.Add(this.labelGender);
            this.Controls.Add(this.labelGroup);
            this.Controls.Add(this.labelCourse);

            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.textBoxSurname);
            this.Controls.Add(this.textBoxGroup);
            this.Controls.Add(this.textBoxCourse);

            this.Controls.Add(this.numYear);
            this.Controls.Add(this.numMonth);
            this.Controls.Add(this.numDay);

            this.Controls.Add(this.radioMale);
            this.Controls.Add(this.radioFemale);

            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.textBoxOutput);

            this.Name = "Form1";
            this.Text = "Лаб. 3 – Анкета студента";

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelSurname;
        private System.Windows.Forms.Label labelDob;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.Label labelCourse;

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxSurname;
        private System.Windows.Forms.TextBox textBoxGroup;
        private System.Windows.Forms.TextBox textBoxCourse;

        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.NumericUpDown numMonth;
        private System.Windows.Forms.NumericUpDown numDay;

        private System.Windows.Forms.RadioButton radioMale;
        private System.Windows.Forms.RadioButton radioFemale;

        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonClose;

        private System.Windows.Forms.TextBox textBoxOutput;
    }
}