namespace Studuo
{
    partial class StudentDashboard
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
            this.contentHost = new System.Windows.Forms.Panel();
            this.sidepanel = new System.Windows.Forms.Panel();
            this.contentpanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.overviewpanel = new System.Windows.Forms.Panel();
            this.profilepanel = new System.Windows.Forms.Panel();
            this.requestpanel = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.myrequestspanel = new System.Windows.Forms.Panel();
            this.feedbackpanel = new System.Windows.Forms.Panel();
            this.contentHost.SuspendLayout();
            this.sidepanel.SuspendLayout();
            this.contentpanel.SuspendLayout();
            this.overviewpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // contentHost
            // 
            this.contentHost.AutoScroll = true;
            this.contentHost.Controls.Add(this.contentpanel);
            this.contentHost.Controls.Add(this.sidepanel);
            this.contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHost.Location = new System.Drawing.Point(0, 0);
            this.contentHost.Name = "contentHost";
            this.contentHost.Size = new System.Drawing.Size(1284, 811);
            this.contentHost.TabIndex = 0;
            // 
            // sidepanel
            // 
            this.sidepanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(78)))));
            this.sidepanel.Controls.Add(this.button6);
            this.sidepanel.Controls.Add(this.button5);
            this.sidepanel.Controls.Add(this.button4);
            this.sidepanel.Controls.Add(this.button3);
            this.sidepanel.Controls.Add(this.button2);
            this.sidepanel.Controls.Add(this.button1);
            this.sidepanel.Controls.Add(this.label1);
            this.sidepanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidepanel.Location = new System.Drawing.Point(0, 0);
            this.sidepanel.Name = "sidepanel";
            this.sidepanel.Size = new System.Drawing.Size(204, 811);
            this.sidepanel.TabIndex = 0;
            // 
            // contentpanel
            // 
            this.contentpanel.BackColor = System.Drawing.Color.White;
            this.contentpanel.Controls.Add(this.overviewpanel);
            this.contentpanel.Controls.Add(this.feedbackpanel);
            this.contentpanel.Controls.Add(this.myrequestspanel);
            this.contentpanel.Controls.Add(this.requestpanel);
            this.contentpanel.Controls.Add(this.profilepanel);
            this.contentpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentpanel.Location = new System.Drawing.Point(204, 0);
            this.contentpanel.Name = "contentpanel";
            this.contentpanel.Size = new System.Drawing.Size(1080, 811);
            this.contentpanel.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Poor Richard", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label1.Location = new System.Drawing.Point(46, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Studuo";
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(9, 79);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(186, 41);
            this.button1.TabIndex = 1;
            this.button1.Text = "Overview";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(9, 126);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(186, 41);
            this.button2.TabIndex = 2;
            this.button2.Text = "My Profile";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(9, 173);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(186, 41);
            this.button3.TabIndex = 3;
            this.button3.Text = "New Request";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(9, 220);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(186, 41);
            this.button4.TabIndex = 4;
            this.button4.Text = "My Request";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.Location = new System.Drawing.Point(9, 267);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(186, 41);
            this.button5.TabIndex = 5;
            this.button5.Text = "Feedback";
            this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button6.FlatAppearance.BorderSize = 2;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Source Code Pro", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.Location = new System.Drawing.Point(9, 726);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(186, 41);
            this.button6.TabIndex = 6;
            this.button6.Text = "Logout";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // overviewpanel
            // 
            this.overviewpanel.Controls.Add(this.label2);
            this.overviewpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.overviewpanel.Location = new System.Drawing.Point(0, 0);
            this.overviewpanel.Name = "overviewpanel";
            this.overviewpanel.Size = new System.Drawing.Size(1080, 811);
            this.overviewpanel.TabIndex = 0;
            // 
            // profilepanel
            // 
            this.profilepanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profilepanel.Location = new System.Drawing.Point(0, 0);
            this.profilepanel.Name = "profilepanel";
            this.profilepanel.Size = new System.Drawing.Size(1080, 811);
            this.profilepanel.TabIndex = 0;
            // 
            // requestpanel
            // 
            this.requestpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.requestpanel.Location = new System.Drawing.Point(0, 0);
            this.requestpanel.Name = "requestpanel";
            this.requestpanel.Size = new System.Drawing.Size(1080, 811);
            this.requestpanel.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "label2";
            // 
            // myrequestspanel
            // 
            this.myrequestspanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.myrequestspanel.Location = new System.Drawing.Point(0, 0);
            this.myrequestspanel.Name = "myrequestspanel";
            this.myrequestspanel.Size = new System.Drawing.Size(1080, 811);
            this.myrequestspanel.TabIndex = 2;
            this.myrequestspanel.Visible = false;
            // 
            // feedbackpanel
            // 
            this.feedbackpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.feedbackpanel.Location = new System.Drawing.Point(0, 0);
            this.feedbackpanel.Name = "feedbackpanel";
            this.feedbackpanel.Size = new System.Drawing.Size(1080, 811);
            this.feedbackpanel.TabIndex = 3;
            // 
            // StudentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 811);
            this.Controls.Add(this.contentHost);
            this.Name = "StudentDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StudentDashboard";
            this.contentHost.ResumeLayout(false);
            this.sidepanel.ResumeLayout(false);
            this.sidepanel.PerformLayout();
            this.contentpanel.ResumeLayout(false);
            this.overviewpanel.ResumeLayout(false);
            this.overviewpanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel contentHost;
        private System.Windows.Forms.Panel sidepanel;
        private System.Windows.Forms.Panel contentpanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Panel overviewpanel;
        private System.Windows.Forms.Panel profilepanel;
        private System.Windows.Forms.Panel requestpanel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel myrequestspanel;
        private System.Windows.Forms.Panel feedbackpanel;
    }
}