using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    
    
    public partial class Form1 : Form
    {
        bool sound = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void playSimpleSound()
        {
            try
            {
                hibaUz2.Visible = false;
                System.Media.SoundPlayer startSoundPlayer = new System.Media.SoundPlayer("doorbell.wav");
                startSoundPlayer.Play();
            }
            catch
            {
                hibaUz2.Visible = true;
            }
            
            
        }

        public void checkolas()
        {
            
            try
            {

                string browserContents = outWB.DocumentText.ToString();
                int jelzes = browserContents.IndexOf("Panel Aktiv") + "Panel Aktiv".Length + 2;
                string jel = browserContents.Substring(jelzes, 1);
                string nyi = browserContents.Substring(jelzes + 2, 1);
                 
                
                //if (jelzes < 0)
                //{
                
                //hibaUz.Visible = true;
                //}
                //else
                //{
                
                hibaUz.Visible = false;
                //}
                
                if (jel == "1")
                {
                    jelLab.Visible = true;
                    if (sound == false)
                    {
                        playSimpleSound();
                        sound = true;
                    }

                }
                else
                {
                    jelLab.Visible = false;
                    sound = false;
                }
                if (nyi == "1")
                {
                    nyiLab.Visible = true;
                }
                else
                {
                    nyiLab.Visible = false;
                }
            }
            catch
            {
                hibaUz.Visible = true;
                
            }
            
        }
               
        private void clearBtn_Click(object sender, EventArgs e)
        {
            outWB.Navigate(ipADD.Text + "/t");
            checkolas();
        }

        private void openBtn_Click(object sender, EventArgs e)
        {
            outWB.Navigate(ipADD.Text + "/n");
            checkolas();
        }

        private void ipsetBtn_Click(object sender, EventArgs e)
        {
            if (ipADD.Enabled == true)
            {
                ipADD.Enabled = false;
                ssBtn.Enabled = true;
            }
            else
            {
                ipADD.Enabled = true;
                ssBtn.Enabled = false;
            }
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
           // 
           // outWB.Document.Body.InnerText = "<HTML>";
           // outWB.Navigate(ipADD.Text);
            //checkolas();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            //outWB.Navigate("about:blank");
            outWB.Navigate(ipADD.Text);
            
            checkolas();
        }

        private void ssBtn_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == true)
            {
                ssBtn.Text = "START";
                timer1.Enabled = false;
                ipsetBtn.Enabled = true;
                nyiLab.Visible = false;
                jelLab.Visible = false;
                hibaUz.Visible = false;
                hibaUz2.Visible = false;
            }
            else
            {
                ssBtn.Text = "STOP";
                timer1.Enabled = true;
                ipsetBtn.Enabled = false;
            }
                
        }

       

    }
}
