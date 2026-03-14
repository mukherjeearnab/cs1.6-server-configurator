// Decompiled with JetBrains decompiler
// Type: SERVERCONFIGTrial.MainWindow
// Assembly: SERVER CONFIG Trial, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 302F799A-B767-47F9-912A-795DE6A97091
// Assembly location: F:\GAMES\Counter Strike 1.6\Counter Strike 1.6 Server Configurator.exe

using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

#nullable disable
namespace SERVERCONFIGTrial;

public class MainWindow : Form
{
  public string sfs;
  private CheckBox checkBox1;
  private Label label2;
  private TextBox textBox1;
  private Label label3;
  private GroupBox groupBox1;
  private TextBox textBox2;
  private RadioButton radioButton1;
  private CheckBox checkBox7;
  private CheckBox checkBox6;
  private CheckBox checkBox5;
  private CheckBox checkBox4;
  private CheckBox checkBox3;
  private Label label13;
  private Label label12;
  private Label label11;
  private Label label10;
  private Label label9;
  private Label label8;
  private Label label7;
  private CheckBox checkBox2;
  private Label label6;
  private RadioButton radioButton3;
  private RadioButton radioButton2;
  private Button button1;
  private GroupBox groupBox2;
  private GroupBox groupBox3;
  private RadioButton radioButton5;
  private RadioButton radioButton4;
  private RadioButton radioButton6;
  private Label label1;
  private TextBox textBox3;
  private Label label;
  private Label label4;
  private RadioButton radioButton7;
  private System.ComponentModel.Container components;

  public MainWindow()
  {
    // ISSUE: fault handler
    try
    {
      this.InitializeComponent();
    }
    __fault
    {
      base.Dispose(true);
    }
  }

  private void \u007EMainWindow()
  {
    if (this.components == null)
      return;
    IDisposable components = (IDisposable) this.components;
    int num;
    if (components != null)
    {
      components.Dispose();
      num = 0;
    }
    else
      num = 0;
  }

  private void InitializeComponent()
  {
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (MainWindow));
    this.checkBox1 = new CheckBox();
    this.label2 = new Label();
    this.textBox1 = new TextBox();
    this.label3 = new Label();
    this.groupBox1 = new GroupBox();
    this.groupBox3 = new GroupBox();
    this.radioButton5 = new RadioButton();
    this.radioButton4 = new RadioButton();
    this.radioButton6 = new RadioButton();
    this.checkBox7 = new CheckBox();
    this.groupBox2 = new GroupBox();
    this.radioButton1 = new RadioButton();
    this.radioButton3 = new RadioButton();
    this.radioButton2 = new RadioButton();
    this.checkBox6 = new CheckBox();
    this.checkBox5 = new CheckBox();
    this.checkBox4 = new CheckBox();
    this.checkBox3 = new CheckBox();
    this.label13 = new Label();
    this.label12 = new Label();
    this.label11 = new Label();
    this.label10 = new Label();
    this.label9 = new Label();
    this.label8 = new Label();
    this.label7 = new Label();
    this.checkBox2 = new CheckBox();
    this.label6 = new Label();
    this.textBox2 = new TextBox();
    this.button1 = new Button();
    this.label1 = new Label();
    this.textBox3 = new TextBox();
    this.label = new Label();
    this.label4 = new Label();
    this.radioButton7 = new RadioButton();
    this.groupBox1.SuspendLayout();
    this.groupBox3.SuspendLayout();
    this.groupBox2.SuspendLayout();
    this.SuspendLayout();
    this.checkBox1.AutoSize = true;
    this.checkBox1.Location = new Point(12, 181);
    this.checkBox1.Name = "checkBox1";
    this.checkBox1.Size = new Size(15, 14);
    this.checkBox1.TabIndex = 0;
    this.checkBox1.UseVisualStyleBackColor = true;
    this.label2.AutoSize = true;
    this.label2.Location = new Point(13, 13);
    this.label2.Name = "label2";
    this.label2.Size = new Size(110, 13);
    this.label2.TabIndex = 3;
    this.label2.Text = "Player Starting Money";
    this.textBox1.Location = new Point(129, 10);
    this.textBox1.Name = "textBox1";
    this.textBox1.Size = new Size(137, 20);
    this.textBox1.TabIndex = 4;
    this.textBox1.Text = "16000";
    this.label3.AutoSize = true;
    this.label3.Location = new Point(6, 16 /*0x10*/);
    this.label3.Name = "label3";
    this.label3.Size = new Size(68, 13);
    this.label3.TabIndex = 5;
    this.label3.Text = "No. of BOT's";
    this.groupBox1.Controls.Add((Control) this.groupBox3);
    this.groupBox1.Controls.Add((Control) this.checkBox7);
    this.groupBox1.Controls.Add((Control) this.groupBox2);
    this.groupBox1.Controls.Add((Control) this.checkBox6);
    this.groupBox1.Controls.Add((Control) this.checkBox5);
    this.groupBox1.Controls.Add((Control) this.checkBox4);
    this.groupBox1.Controls.Add((Control) this.checkBox3);
    this.groupBox1.Controls.Add((Control) this.label13);
    this.groupBox1.Controls.Add((Control) this.label12);
    this.groupBox1.Controls.Add((Control) this.label11);
    this.groupBox1.Controls.Add((Control) this.label10);
    this.groupBox1.Controls.Add((Control) this.label9);
    this.groupBox1.Controls.Add((Control) this.checkBox1);
    this.groupBox1.Controls.Add((Control) this.label8);
    this.groupBox1.Controls.Add((Control) this.label7);
    this.groupBox1.Controls.Add((Control) this.checkBox2);
    this.groupBox1.Controls.Add((Control) this.label6);
    this.groupBox1.Controls.Add((Control) this.textBox2);
    this.groupBox1.Controls.Add((Control) this.label3);
    this.groupBox1.Location = new Point(12, 49);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new Size((int) byte.MaxValue, 306);
    this.groupBox1.TabIndex = 6;
    this.groupBox1.TabStop = false;
    this.groupBox1.Text = "BOT Configs.";
    this.groupBox3.Controls.Add((Control) this.radioButton7);
    this.groupBox3.Controls.Add((Control) this.radioButton5);
    this.groupBox3.Controls.Add((Control) this.radioButton4);
    this.groupBox3.Controls.Add((Control) this.radioButton6);
    this.groupBox3.Location = new Point(6, 87);
    this.groupBox3.Name = "groupBox3";
    this.groupBox3.Size = new Size(243, 42);
    this.groupBox3.TabIndex = 12;
    this.groupBox3.TabStop = false;
    this.groupBox3.Text = "BOT's Difficulty";
    this.radioButton5.AutoSize = true;
    this.radioButton5.Location = new Point(60, 19);
    this.radioButton5.Name = "radioButton5";
    this.radioButton5.Size = new Size(58, 17);
    this.radioButton5.TabIndex = 13;
    this.radioButton5.TabStop = true;
    this.radioButton5.Text = "Normal";
    this.radioButton5.UseVisualStyleBackColor = true;
    this.radioButton4.AutoSize = true;
    this.radioButton4.Location = new Point(178, 19);
    this.radioButton4.Name = "radioButton4";
    this.radioButton4.Size = new Size(55, 17);
    this.radioButton4.TabIndex = 12;
    this.radioButton4.TabStop = true;
    this.radioButton4.Text = "Expert";
    this.radioButton4.UseVisualStyleBackColor = true;
    this.radioButton4.CheckedChanged += new EventHandler(this.radioButton4_CheckedChanged);
    this.radioButton6.AutoSize = true;
    this.radioButton6.Location = new Point(124, 19);
    this.radioButton6.Name = "radioButton6";
    this.radioButton6.Size = new Size(48 /*0x30*/, 17);
    this.radioButton6.TabIndex = 14;
    this.radioButton6.TabStop = true;
    this.radioButton6.Text = "Hard";
    this.radioButton6.UseVisualStyleBackColor = true;
    this.checkBox7.AutoSize = true;
    this.checkBox7.Location = new Point(12, 283);
    this.checkBox7.Name = "checkBox7";
    this.checkBox7.Size = new Size(15, 14);
    this.checkBox7.TabIndex = 28;
    this.checkBox7.UseVisualStyleBackColor = true;
    this.groupBox2.Controls.Add((Control) this.radioButton1);
    this.groupBox2.Controls.Add((Control) this.radioButton3);
    this.groupBox2.Controls.Add((Control) this.radioButton2);
    this.groupBox2.Location = new Point(6, 39);
    this.groupBox2.Name = "groupBox2";
    this.groupBox2.Size = new Size(140, 42);
    this.groupBox2.TabIndex = 11;
    this.groupBox2.TabStop = false;
    this.groupBox2.Text = "Bots Join";
    this.radioButton1.AutoSize = true;
    this.radioButton1.Location = new Point(55, 19);
    this.radioButton1.Name = "radioButton1";
    this.radioButton1.Size = new Size(39, 17);
    this.radioButton1.TabIndex = 8;
    this.radioButton1.TabStop = true;
    this.radioButton1.Text = "CT";
    this.radioButton1.UseVisualStyleBackColor = true;
    this.radioButton3.AutoSize = true;
    this.radioButton3.Location = new Point(6, 19);
    this.radioButton3.Name = "radioButton3";
    this.radioButton3.Size = new Size(43, 17);
    this.radioButton3.TabIndex = 10;
    this.radioButton3.TabStop = true;
    this.radioButton3.Text = "Any";
    this.radioButton3.UseVisualStyleBackColor = true;
    this.radioButton2.AutoSize = true;
    this.radioButton2.Location = new Point(100, 19);
    this.radioButton2.Name = "radioButton2";
    this.radioButton2.Size = new Size(32 /*0x20*/, 17);
    this.radioButton2.TabIndex = 9;
    this.radioButton2.TabStop = true;
    this.radioButton2.Text = "T";
    this.radioButton2.UseVisualStyleBackColor = true;
    this.checkBox6.AutoSize = true;
    this.checkBox6.Location = new Point(12, 262);
    this.checkBox6.Name = "checkBox6";
    this.checkBox6.Size = new Size(15, 14);
    this.checkBox6.TabIndex = 27;
    this.checkBox6.UseVisualStyleBackColor = true;
    this.checkBox5.AutoSize = true;
    this.checkBox5.Location = new Point(12, 241);
    this.checkBox5.Name = "checkBox5";
    this.checkBox5.Size = new Size(15, 14);
    this.checkBox5.TabIndex = 26;
    this.checkBox5.UseVisualStyleBackColor = true;
    this.checkBox4.AutoSize = true;
    this.checkBox4.Location = new Point(12, 221);
    this.checkBox4.Name = "checkBox4";
    this.checkBox4.Size = new Size(15, 14);
    this.checkBox4.TabIndex = 25;
    this.checkBox4.UseVisualStyleBackColor = true;
    this.checkBox3.AutoSize = true;
    this.checkBox3.Location = new Point(12, 201);
    this.checkBox3.Name = "checkBox3";
    this.checkBox3.Size = new Size(15, 14);
    this.checkBox3.TabIndex = 24;
    this.checkBox3.UseVisualStyleBackColor = true;
    this.label13.AutoSize = true;
    this.label13.Location = new Point(48 /*0x30*/, 241);
    this.label13.Name = "label13";
    this.label13.Size = new Size(52, 13);
    this.label13.TabIndex = 23;
    this.label13.Text = "Shotguns";
    this.label12.AutoSize = true;
    this.label12.Location = new Point(48 /*0x30*/, 181);
    this.label12.Name = "label12";
    this.label12.Size = new Size(76, 13);
    this.label12.TabIndex = 22;
    this.label12.Text = "Machine Guns";
    this.label11.AutoSize = true;
    this.label11.Location = new Point(48 /*0x30*/, 283);
    this.label11.Name = "label11";
    this.label11.Size = new Size(98, 13);
    this.label11.TabIndex = 21;
    this.label11.Text = "Sub Machine Guns";
    this.label10.AutoSize = true;
    this.label10.Location = new Point(48 /*0x30*/, 262);
    this.label10.Name = "label10";
    this.label10.Size = new Size(42, 13);
    this.label10.TabIndex = 20;
    this.label10.Text = "Snipers";
    this.label9.AutoSize = true;
    this.label9.Location = new Point(48 /*0x30*/, 201);
    this.label9.Name = "label9";
    this.label9.Size = new Size(37, 13);
    this.label9.TabIndex = 19;
    this.label9.Text = "Pistols";
    this.label8.AutoSize = true;
    this.label8.Location = new Point(48 /*0x30*/, 221);
    this.label8.Name = "label8";
    this.label8.Size = new Size(35, 13);
    this.label8.TabIndex = 18;
    this.label8.Text = "Rifiles";
    this.label7.AutoSize = true;
    this.label7.Location = new Point(48 /*0x30*/, 161);
    this.label7.Name = "label7";
    this.label7.Size = new Size(59, 13);
    this.label7.TabIndex = 17;
    this.label7.Text = "Greanades";
    this.checkBox2.AutoSize = true;
    this.checkBox2.Location = new Point(12, 161);
    this.checkBox2.Name = "checkBox2";
    this.checkBox2.Size = new Size(15, 14);
    this.checkBox2.TabIndex = 16 /*0x10*/;
    this.checkBox2.UseVisualStyleBackColor = true;
    this.label6.AutoSize = true;
    this.label6.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.label6.Location = new Point(9, 137);
    this.label6.Name = "label6";
    this.label6.Size = new Size(98, 16 /*0x10*/);
    this.label6.TabIndex = 15;
    this.label6.Text = "BOT Weapons";
    this.textBox2.Location = new Point(111, 13);
    this.textBox2.Name = "textBox2";
    this.textBox2.Size = new Size(138, 20);
    this.textBox2.TabIndex = 6;
    this.textBox2.Text = "20";
    this.button1.Location = new Point(12, 403);
    this.button1.Name = "button1";
    this.button1.Size = new Size((int) byte.MaxValue, 23);
    this.button1.TabIndex = 7;
    this.button1.Text = "Save Configuration File";
    this.button1.UseVisualStyleBackColor = true;
    this.button1.Click += new EventHandler(this.button1_Click);
    this.label1.AutoSize = true;
    this.label1.Location = new Point(12, 367);
    this.label1.Name = "label1";
    this.label1.Size = new Size(54, 13);
    this.label1.TabIndex = 8;
    this.label1.Text = "File Name";
    this.textBox3.Location = new Point(73, 364);
    this.textBox3.Name = "textBox3";
    this.textBox3.Size = new Size(193, 20);
    this.textBox3.TabIndex = 9;
    this.textBox3.Text = "Quinn";
    this.label.AutoSize = true;
    this.label.Location = new Point(12, 430);
    this.label.Name = "label";
    this.label.Size = new Size(0, 13);
    this.label.TabIndex = 10;
    this.label4.AutoSize = true;
    this.label4.Font = new Font("Segoe Print", 9f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    this.label4.Location = new Point(138, 426);
    this.label4.Name = "label4";
    this.label4.Size = new Size(137, 21);
    this.label4.TabIndex = 11;
    this.label4.Text = "Created by Arnab M.";
    this.radioButton7.AutoSize = true;
    this.radioButton7.Location = new Point(6, 19);
    this.radioButton7.Name = "radioButton7";
    this.radioButton7.Size = new Size(48 /*0x30*/, 17);
    this.radioButton7.TabIndex = 29;
    this.radioButton7.TabStop = true;
    this.radioButton7.Text = "Easy";
    this.radioButton7.UseVisualStyleBackColor = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(278, 448);
    this.Controls.Add((Control) this.label4);
    this.Controls.Add((Control) this.label);
    this.Controls.Add((Control) this.textBox3);
    this.Controls.Add((Control) this.label1);
    this.Controls.Add((Control) this.button1);
    this.Controls.Add((Control) this.groupBox1);
    this.Controls.Add((Control) this.textBox1);
    this.Controls.Add((Control) this.label2);
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MaximizeBox = false;
    this.Name = nameof (MainWindow);
    this.Text = "CS 1.6 Server Config.";
    this.groupBox1.ResumeLayout(false);
    this.groupBox1.PerformLayout();
    this.groupBox3.ResumeLayout(false);
    this.groupBox3.PerformLayout();
    this.groupBox2.ResumeLayout(false);
    this.groupBox2.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  private void button1_Click(object sender, EventArgs e)
  {
    string str1 = (string) null;
    string str2 = (string) null;
    string str3 = (string) null;
    string str4 = (string) null;
    string str5 = (string) null;
    string str6 = (string) null;
    string str7 = (string) null;
    string str8 = (string) null;
    string str9 = (string) null;
    string str10 = (string) null;
    string str11 = (string) null;
    str1 = (string) null;
    str2 = (string) null;
    str3 = (string) null;
    str4 = (string) null;
    str5 = (string) null;
    str6 = (string) null;
    str7 = (string) null;
    str8 = (string) null;
    str9 = (string) null;
    str10 = (string) null;
    str11 = (string) null;
    string text1 = this.textBox1.Text;
    string text2 = this.textBox2.Text;
    string RAWbotjoin = !this.radioButton3.Checked ? (!this.radioButton1.Checked ? "t" : "ct") : "any";
    if (this.radioButton5.Checked)
      str4 = "1";
    string RAWbotdiff = !this.radioButton6.Checked ? "3" : "2";
    if (this.radioButton5.Checked)
      RAWbotdiff = "1";
    if (this.radioButton7.Checked)
      RAWbotdiff = "0";
    string RAWBOTWEAPONgreanades = !this.checkBox2.Checked ? "0" : "1";
    string RAWBOTWEAPONmg = !this.checkBox1.Checked ? "0" : "1";
    string RAWBOTWEAPONpistols = !this.checkBox3.Checked ? "0" : "1";
    string RAWBOTWEAPONrifiles = !this.checkBox4.Checked ? "0" : "1";
    string RAWBOTWEAPONshotguns = !this.checkBox5.Checked ? "0" : "1";
    string RAWBOTWEAPONsnipers = !this.checkBox6.Checked ? "0" : "1";
    string RAWBOTWEAPONsmg = !this.checkBox7.Checked ? "0" : "1";
    \u003CModule\u003E.FileWrite\u002EDataIN("cstrike\\" + this.textBox3.Text + ".cfg", text1, text2, RAWbotjoin, RAWbotdiff, RAWBOTWEAPONgreanades, RAWBOTWEAPONmg, RAWBOTWEAPONsmg, RAWBOTWEAPONrifiles, RAWBOTWEAPONpistols, RAWBOTWEAPONsnipers, RAWBOTWEAPONshotguns);
    this.button1.ForeColor = Color.Lime;
  }

  private void radioButton4_CheckedChanged(object sender, EventArgs e)
  {
  }

  [HandleProcessCorruptedStateExceptions]
  protected override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
  {
    if (A_0)
    {
      try
      {
        this.\u007EMainWindow();
      }
      finally
      {
        base.Dispose(true);
      }
    }
    else
      base.Dispose(false);
  }
}
