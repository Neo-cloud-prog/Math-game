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
    public partial class frmGame : Form
    {
        enum enLevel { Easy, Mid, Hard, MixLevel}
        enum enOprationType { Add, Sub, Mult, Dev, MixOpr }
        struct stGameInfo
        {
            public string Level;
            public string OpaerationType;
            public int NumberOfQuetions;
            public int WrongAnswers;
            public int RigthAnswers;
            public int ConvergentAnswers;
        }
        stGameInfo GameInfo;
        class clsQuestion
        {
            public string Question { get; set; }
            public int RigthAnswer { get; set; }
        }
        private List<clsQuestion> QuestionsList = new List<clsQuestion>();
        private int QuestionTracker = 0;
        private Random RnadomNumber = new Random();
        public frmGame(string Level, string OpaerationType, int NumberOfQuetions)
        {
            this.GameInfo.Level = Level;
            this.GameInfo.OpaerationType = OpaerationType;
            this.GameInfo.NumberOfQuetions = NumberOfQuetions;
            InitializeComponent();
        }
        private enLevel GatLevel()
        {
            enLevel[] ArrayLevels = { enLevel.Easy, enLevel.Mid, enLevel.Hard, enLevel.MixLevel };
            if (GameInfo.Level == "Easy")
            {
                return ArrayLevels[0];
            } 
            else if (GameInfo.Level == "Medium")
            {
                return ArrayLevels[1];
            }
            else if (GameInfo.Level == "Hard")
            {
                return ArrayLevels[2];
            }
            else
            {
                return ArrayLevels[RnadomNumber.Next(0, ArrayLevels.Length)];
            }
        }
        private int GetNumber()
        {
            int[] ArrayOfNumbers = { RnadomNumber.Next(1, 9), RnadomNumber.Next(10, 100), RnadomNumber.Next(99, 1000) };
            switch(GatLevel())
            {
                case enLevel.Easy:
                    return ArrayOfNumbers[0];
                case enLevel.Mid:
                    return ArrayOfNumbers[1];
                case enLevel.Hard:
                    return ArrayOfNumbers[2];
                default:
                    return ArrayOfNumbers[RnadomNumber.Next(0, ArrayOfNumbers.Length)];
            }
        }
        private enOprationType GetOperationType()
        {
            enOprationType[] ArrayOfOpr = { enOprationType.Add, enOprationType.Sub, enOprationType.Mult, enOprationType.Dev, enOprationType.MixOpr };
            if (GameInfo.OpaerationType == "+")
            {
                return ArrayOfOpr[0];
            }
            else if (GameInfo.Level == "-")
            {
                return ArrayOfOpr[1];
            }
            else if (GameInfo.Level == "*")
            {
                return ArrayOfOpr[2];
            }
            else if (GameInfo.Level == "/")
            {
                return ArrayOfOpr[3];
            }
            else
            {
                return ArrayOfOpr[RnadomNumber.Next(0, ArrayOfOpr.Length)];
            }
        }
        private char GetOperation()
        {
            char[] ArrayOfOprations = { '+', '-', '*', '/' };
            switch (GetOperationType())
            {
                case enOprationType.Add:
                    return ArrayOfOprations[0];
                case enOprationType.Sub:
                    return ArrayOfOprations[1];
                case enOprationType.Mult:
                    return ArrayOfOprations[2];
                case enOprationType.Dev:
                    return ArrayOfOprations[3];
                default:
                    return ArrayOfOprations[RnadomNumber.Next(0, ArrayOfOprations.Length)];
            }
        }
        private int Calculate(int Number1, int Number2, char Opr)
        {
            switch(Opr)
            {
                case '+':
                   return Number1 + Number2;
                case '-':
                    return Number1 - Number2;
                case '*':
                    return Number1 * Number2;
                default:
                    return Number1 / Number2;
            }
        }
        private void MakeCurrentQuestion()
        {
            int Number1 = GetNumber();
            int Number2 = GetNumber();
            char Operation = GetOperation();
            clsQuestion QuestionClass = new clsQuestion();
            QuestionClass.Question = Number1 + " " + Operation + " " + Number2;
            QuestionClass.RigthAnswer = Calculate(Number1, Number2, Operation);
            QuestionsList.Add(QuestionClass);
        }
        private void ShowCurrentQuestion()
        {
            lbQuestion.Text = QuestionsList[QuestionTracker].Question;
        }
        private void UpdateQuestionNumber()
        {
            lbQuestionNumber.Text = (QuestionTracker + 1) + "/" + GameInfo.NumberOfQuetions;
        }
        private void CheckRigthAnswer()
        {
            int UsreAnswer = Convert.ToInt32(txtAnswer.Text);
            int RigthAnswer = QuestionsList[QuestionTracker].RigthAnswer;
            if (UsreAnswer == RigthAnswer)
            {
                GameInfo.RigthAnswers++;
                lbCountRigthAnswers.Text = GameInfo.RigthAnswers.ToString();
            } else if ((UsreAnswer + 3) == RigthAnswer || (UsreAnswer + 2) == RigthAnswer || (UsreAnswer + 1) == RigthAnswer)
            {
                GameInfo.ConvergentAnswers++;
                lbCountConvergentAnswers.Text = GameInfo.ConvergentAnswers.ToString();
            } else
            {
                GameInfo.WrongAnswers++;
                lbCountWrongAnswers.Text = GameInfo.WrongAnswers.ToString();
            }
        }
        private void SetResult()
        {
            if (GameInfo.RigthAnswers == GameInfo.NumberOfQuetions)
            {
                lbResult.Text = "Smart";
                lbFace.Text = "🤓";
            } else if (GameInfo.RigthAnswers >= (GameInfo.NumberOfQuetions / 2))
            {
                lbResult.Text = "Good";
                lbFace.Text = "🙂";
            } else
            {
                lbResult.Text = "Stupid";
                lbFace.Text = "😵";
            }
        }
        private void SetNumberOfRigthAnswers()
        {
            lbNumberOfRigthAnswers.Text = GameInfo.RigthAnswers + "/" + GameInfo.NumberOfQuetions;
        }
        private void EndGame()
        {
            pnlGameResult.Visible = true;
            SetNumberOfRigthAnswers();
            SetResult();
        }
        private void Shuffel<T>(ref T[] Array)
        {
            Random rdm = new Random();
            for (int i = Array.Length - 1; i > 0; i--)
            {
                int j = rdm.Next(i + 1);
                T Temp = Array[i];
                Array[i] = Array[j];
                Array[j] = Temp;
            }
        }
        private void TakeHint()
        {
            if (GameInfo.RigthAnswers >= 1)
            {
                string Result = "";
                for (int i = 0; i < QuestionsList[QuestionTracker].RigthAnswer; i++)
                {
                    Result += " | ";
                }
                MessageBox.Show("Want a hint hhhh Well take a hint: " + Result);
                if (QuestionsList[QuestionTracker].RigthAnswer > 100)
                {
                    if (MessageBox.Show("Oh! this is greater than 100 do you want a simple hint?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        Button[] btns = { button1, button2, button3 };
                        Shuffel<Button>(ref btns);
                        btns[0].Text = RnadomNumber.Next(0, btns.Length).ToString();
                        btns[1].Text = RnadomNumber.Next(0, btns.Length).ToString();
                        btns[2].Text = QuestionsList[QuestionTracker].RigthAnswer.ToString();
                        gbSimpleHint.Visible = true;
                    }
                }
                lbHint.Enabled = false;
            } else
            {
                MessageBox.Show("Answer a question first");
            }
        }
        private void RestartGame()
        {
            pnlGameResult.Visible = false;
            lbCountConvergentAnswers.Text = "0";
            lbCountRigthAnswers.Text = "0";
            lbCountWrongAnswers.Text = "0";
            btnNext.Enabled = false;
            GameInfo.ConvergentAnswers = 0;
            GameInfo.RigthAnswers = 0;
            GameInfo.WrongAnswers = 0;
            QuestionTracker = 0;
            txtAnswer.Enabled = true;
            txtAnswer.Text = "";
            ShowCurrentQuestion();
        }
        private void frmGame_Load(object sender, EventArgs e)
        {
            MakeCurrentQuestion();
            ShowCurrentQuestion();
            UpdateQuestionNumber();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if ((QuestionTracker + 1) < GameInfo.NumberOfQuetions)
            {
                QuestionTracker++;
                MakeCurrentQuestion();
                ShowCurrentQuestion();
                UpdateQuestionNumber();
                txtAnswer.Enabled = true;
                btnNext.Enabled = false;
                txtAnswer.Text = "";
                gbSimpleHint.Visible = false;
            } else
            {
                EndGame();
            }
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckRigthAnswer();
            txtAnswer.Enabled = false;
            btnNext.Enabled = true;
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
        private void lbHint_Click(object sender, EventArgs e)
        {
            TakeHint();
        }
    }
}
