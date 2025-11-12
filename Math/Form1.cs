using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Math
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string Level = cmbLevel.SelectedItem.ToString();
            string OprationType = cmbOpr.SelectedItem.ToString();
            int QuestionsCount = Convert.ToInt32(txtQuestionCount.Text);
            Form Game = new frmGame(Level, OprationType, QuestionsCount);
            Game.ShowDialog();
        }
    }
}
