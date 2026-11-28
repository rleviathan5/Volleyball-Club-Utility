using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Volleyball_Utility
{
    public partial class MatchOrderForm : Form
    {
        private Dictionary<string, int> names;
        private Size originalFormSize;
        private Dictionary<Control, Rectangle> controlBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();

        private int repeatCount = 0;
        private int currentRound = 0;
        private int numberOfCourts = 2; //this is specific to the current club needs. submit a pull request if abertay volleyball ever changes venues!
        private List<int[]> matchSchedule = new List<int[]>(); //what is this diabolical thing

        public MatchOrderForm(Dictionary<string, int> names)
        {
            InitializeComponent();
            this.names = names;
            GenerateMatchOrder();
        }

        private void GenerateMatchOrder()
        {
            int numberOfTeams = Math.Min(7, (int)Math.Ceiling(names.Count / 6.0));

            matchSchedule.Clear();

            if (numberOfTeams < 2)
            {
                currentRound = 0;
                ClearCourts();
                return;
            }
            
            List<int> teams = Enumerable.Range (1, numberOfTeams).ToList();

            if (numberOfTeams % 2 != 0)
            {
                teams.Add(0);
            }

            int totalRounds = teams.Count - 1;
            int matchesPerRound = teams.Count / 2;

            //generate the round robin
            for (int round = 0; round < totalRounds;  round++)
            {
                for (int match = 0; match < matchesPerRound; match++)
                {
                    int team1 = teams[match];
                    int team2 = teams[teams.Count - 1 - match];

                    if (team1 != 0 && team2 != 0) //team 0 is the currently sitting out team
                    {
                        matchSchedule.Add(new int[] { team1, team2 });
                    }
                }

                int lastTeam = teams[teams.Count - 1];

                teams.RemoveAt(teams.Count - 1);
                teams.Insert(1, lastTeam);
            }

            int totalPages = (int)Math.Ceiling((double)matchSchedule.Count / numberOfCourts);
            currentRound = Math.Max(0, Math.Min(currentRound, totalPages - 1));

            DisplayCurrentRound();
        }

        private void DisplayCurrentRound()
        {
            ClearCourts();

            int startMatch = currentRound * numberOfCourts;

            for (int court = 1;  court <= numberOfCourts; court++)
            {
                int matchIndex = startMatch + court - 1;

                if (matchIndex >= matchSchedule.Count)
                    break;

                int team1 = matchSchedule[matchIndex][0];
                int team2 = matchSchedule[matchIndex][1];

                TextBox leftTextBox = FindTextBox($"court{court}LeftTextBox");
                TextBox rightTextBox = FindTextBox($"court{court}RightTextBox");

                if (leftTextBox != null && rightTextBox != null)
                {
                    leftTextBox.Text = $"Team {team1}";
                    rightTextBox.Text = $"Team {team2}";
                }
            }
        }

        private void ClearCourts()
        {
            for (int court = 1; court <= numberOfCourts; court++)
            {
                TextBox leftTextBox = FindTextBox($"court{court}LeftTextBox");
                TextBox rightTextBox = FindTextBox($"court{court}RightTextBox");

                leftTextBox.Clear();
                rightTextBox.Clear();
            }
        }

        private TextBox FindTextBox(string name)
        {
            Control[] controls = this.Controls.Find(name, true);

            if (controls.Length > 0)
            {
                return controls[0] as TextBox;
            }
            return null;
        }

        private void MatchOrderForm_Load(object sender, EventArgs e)
        {
            originalFormSize = this.Size;
            foreach (Control ctrl in this.Controls)
            {
                controlBounds[ctrl] = ctrl.Bounds;
                originalFontSizes[ctrl] = ctrl.Font.Size;
            }
        }

        private void MatchOrderForm_Resize(object sender, EventArgs e)
        {
            float xRatio = (float)this.Width / originalFormSize.Width;
            float yRatio = (float)this.Height / originalFormSize.Height;
            float fontRatio = Math.Max(xRatio, yRatio);

            foreach (Control ctrl in this.Controls)
            {
                Rectangle original = controlBounds[ctrl];
                ctrl.SetBounds(
                    (int)(original.X * xRatio),
                    (int)(original.Y * yRatio),
                    (int)(original.Width * xRatio),
                    (int)(original.Height * yRatio)
                    );

                float originalFontSize = originalFontSizes[ctrl];

                ctrl.Font = new Font(ctrl.Font.FontFamily, originalFontSize * fontRatio, ctrl.Font.Style);
            }
            titleLabel.Left = (this.ClientSize.Width - titleLabel.Width) / 2;
        }

        private void forwardArrowButton_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)matchSchedule.Count / numberOfCourts);

            if (totalPages > 0)
            {
                currentRound++;
                if (currentRound >= totalPages)
                {
                    currentRound = 0; 
                    repeatCount++;
                }
                
                DisplayCurrentRound();
                matchInfoLabel.Text = $"Match {currentRound + 1} ({repeatCount} {(repeatCount == 1 ? "repeat" : "repeats")})";
            }
        }

        private void backArrowButton_Click(object sender, EventArgs e)
        {
            if (currentRound == 0 && repeatCount == 0) return;
            int totalPages = (int)Math.Ceiling((double)matchSchedule.Count / numberOfCourts);
            if (totalPages > 0)
            {
                currentRound--;
                if (currentRound < 0)
                {
                    currentRound = totalPages - 1;
                    repeatCount = Math.Max(0, repeatCount - 1);
                }
                DisplayCurrentRound();
                matchInfoLabel.Text = $"Match {currentRound + 1} ({repeatCount} {(repeatCount == 1 ? "repeat" : "repeats")})";
            }
        }
    }
}
