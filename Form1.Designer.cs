namespace WindowsFormsApplication1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.outWB = new System.Windows.Forms.WebBrowser();
            this.clearBtn = new System.Windows.Forms.Button();
            this.openBtn = new System.Windows.Forms.Button();
            this.ipADD = new System.Windows.Forms.TextBox();
            this.ipsetBtn = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.jelLab = new System.Windows.Forms.Label();
            this.nyiLab = new System.Windows.Forms.Label();
            this.ssBtn = new System.Windows.Forms.Button();
            this.hibaUz = new System.Windows.Forms.Label();
            this.hibaUz2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // outWB
            // 
            this.outWB.Location = new System.Drawing.Point(12, 12);
            this.outWB.MinimumSize = new System.Drawing.Size(20, 20);
            this.outWB.Name = "outWB";
            this.outWB.ScrollBarsEnabled = false;
            this.outWB.Size = new System.Drawing.Size(212, 53);
            this.outWB.TabIndex = 0;
            // 
            // clearBtn
            // 
            this.clearBtn.Location = new System.Drawing.Point(233, 13);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(93, 23);
            this.clearBtn.TabIndex = 2;
            this.clearBtn.Text = "Törlés";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // openBtn
            // 
            this.openBtn.Location = new System.Drawing.Point(233, 42);
            this.openBtn.Name = "openBtn";
            this.openBtn.Size = new System.Drawing.Size(93, 23);
            this.openBtn.TabIndex = 3;
            this.openBtn.Text = "Nyitás";
            this.openBtn.UseVisualStyleBackColor = true;
            this.openBtn.Click += new System.EventHandler(this.openBtn_Click);
            // 
            // ipADD
            // 
            this.ipADD.Enabled = false;
            this.ipADD.Location = new System.Drawing.Point(12, 246);
            this.ipADD.Name = "ipADD";
            this.ipADD.Size = new System.Drawing.Size(129, 20);
            this.ipADD.TabIndex = 4;
            this.ipADD.Text = "10.36.1.233";
            // 
            // ipsetBtn
            // 
            this.ipsetBtn.Location = new System.Drawing.Point(147, 244);
            this.ipsetBtn.Name = "ipsetBtn";
            this.ipsetBtn.Size = new System.Drawing.Size(90, 23);
            this.ipsetBtn.TabIndex = 5;
            this.ipsetBtn.Text = "IP Beállítás";
            this.ipsetBtn.UseVisualStyleBackColor = true;
            this.ipsetBtn.Click += new System.EventHandler(this.ipsetBtn_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // jelLab
            // 
            this.jelLab.AutoSize = true;
            this.jelLab.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.jelLab.ForeColor = System.Drawing.Color.Red;
            this.jelLab.Location = new System.Drawing.Point(24, 80);
            this.jelLab.Name = "jelLab";
            this.jelLab.Size = new System.Drawing.Size(293, 73);
            this.jelLab.TabIndex = 6;
            this.jelLab.Text = "JELZÉS!";
            this.jelLab.Visible = false;
            // 
            // nyiLab
            // 
            this.nyiLab.AutoSize = true;
            this.nyiLab.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.nyiLab.ForeColor = System.Drawing.Color.Green;
            this.nyiLab.Location = new System.Drawing.Point(67, 160);
            this.nyiLab.Name = "nyiLab";
            this.nyiLab.Size = new System.Drawing.Size(216, 73);
            this.nyiLab.TabIndex = 7;
            this.nyiLab.Text = "Nyitás";
            this.nyiLab.Visible = false;
            // 
            // ssBtn
            // 
            this.ssBtn.Location = new System.Drawing.Point(243, 244);
            this.ssBtn.Name = "ssBtn";
            this.ssBtn.Size = new System.Drawing.Size(83, 23);
            this.ssBtn.TabIndex = 8;
            this.ssBtn.Text = "START";
            this.ssBtn.UseVisualStyleBackColor = true;
            this.ssBtn.Click += new System.EventHandler(this.ssBtn_Click);
            // 
            // hibaUz
            // 
            this.hibaUz.AutoSize = true;
            this.hibaUz.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.hibaUz.ForeColor = System.Drawing.Color.DarkRed;
            this.hibaUz.Location = new System.Drawing.Point(11, 145);
            this.hibaUz.Name = "hibaUz";
            this.hibaUz.Size = new System.Drawing.Size(321, 20);
            this.hibaUz.TabIndex = 9;
            this.hibaUz.Text = "Vezérlő nem elérhető vagy hibás a cím!";
            this.hibaUz.Visible = false;
            // 
            // hibaUz2
            // 
            this.hibaUz2.AutoSize = true;
            this.hibaUz2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.hibaUz2.ForeColor = System.Drawing.Color.Red;
            this.hibaUz2.Location = new System.Drawing.Point(46, 70);
            this.hibaUz2.Name = "hibaUz2";
            this.hibaUz2.Size = new System.Drawing.Size(157, 16);
            this.hibaUz2.TabIndex = 10;
            this.hibaUz2.Text = "Nincs meg a hangfájl!";
            this.hibaUz2.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(338, 278);
            this.Controls.Add(this.hibaUz2);
            this.Controls.Add(this.hibaUz);
            this.Controls.Add(this.ssBtn);
            this.Controls.Add(this.nyiLab);
            this.Controls.Add(this.jelLab);
            this.Controls.Add(this.ipsetBtn);
            this.Controls.Add(this.ipADD);
            this.Controls.Add(this.openBtn);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.outWB);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Ajtó Vezérlő";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.WebBrowser outWB;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button openBtn;
        private System.Windows.Forms.TextBox ipADD;
        private System.Windows.Forms.Button ipsetBtn;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label jelLab;
        private System.Windows.Forms.Label nyiLab;
        private System.Windows.Forms.Button ssBtn;
        private System.Windows.Forms.Label hibaUz;
        private System.Windows.Forms.Label hibaUz2;
    }
}

