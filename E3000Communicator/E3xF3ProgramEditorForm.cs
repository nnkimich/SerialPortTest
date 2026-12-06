using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace E3000Communicator
{
    public partial class E3xF3ProgramEditorForm : Form
    {
        public static int mul = 2;

        public static int Y3XOFFSET = -250;
        public static int XOFFSET = -500;
        public static int xSTART = 260 * mul + XOFFSET;  // point START
        public static int ySTART = 280 * mul + Y3XOFFSET;

        public static int xEND = 795 * mul + XOFFSET;  // point END
        public static int yEND = 280 * mul + Y3XOFFSET;

        public static int xDOWN = 795 * mul + XOFFSET;  // point DOWN - table is down
        public static int yDOWN = 265 * mul + Y3XOFFSET;

        public static int xOPEN = 755 * mul + XOFFSET;  // point OPEN - table start to open
        public static int yOPEN = 175 * mul + Y3XOFFSET;

        public static int xCOOL = 710 * mul + XOFFSET;  // point COOL - cooling
        public static int yCOOL = 140 * mul + Y3XOFFSET;

        public static int xPH = 665 * mul + XOFFSET;  // point PH - pressing hold
        public static int yPH = 140 * mul + Y3XOFFSET;

        public static int xF3H = 620 * mul + XOFFSET;  // point F3H - FIRE3 hold
        public static int yF3H = 140 * mul + Y3XOFFSET;

        public static int xF3R = 575 * mul + XOFFSET;  // point F3R - FIRE3 rise
        public static int yF3R = 175 * mul + Y3XOFFSET;

        public static int xF2H = 530 * mul + XOFFSET;  // point F2H - FIRE2 hold
        public static int yF2H = 175 * mul + Y3XOFFSET;

        public static int xF2R = 485 * mul + XOFFSET;  // point F2R - FIRE2 rise
        public static int yF2R = 205 * mul + Y3XOFFSET;

        public static int xF1H = 440 * mul + XOFFSET;  // point F1H - FIRE1 hold
        public static int yF1H = 205 * mul + Y3XOFFSET;

        public static int xF1R = 395 * mul + XOFFSET;  // point F1R - FIRE1 rise
        public static int yF1R = 235 * mul + Y3XOFFSET;

        public static int xD2H = 350 * mul + XOFFSET;  // point D2H - DRY2 hold
        public static int yD2H = 235 * mul + Y3XOFFSET;

        public static int xD2R = 305 * mul + XOFFSET;  // point D2R - DRY2 rise
        public static int yD2R = 265 * mul + Y3XOFFSET;

        public static int xD1H = 260 * mul + XOFFSET;  // point D1H - DRY1 hold
        public static int yD1H = 265 * mul + Y3XOFFSET;

        public static Point START = new Point(xSTART, ySTART);
        public static Point END = new Point(xEND, yEND);
        public static Point DOWN = new Point(xDOWN, yDOWN);
        public static Point OPEN = new Point(xOPEN, yOPEN);
        public static Point COOL = new Point(xCOOL, yCOOL);
        public static Point PRESS = new Point(xPH, yPH);
        public static Point F3H = new Point(xF3H, yF3H);
        public static Point F3R = new Point(xF3R, yF3R);
        public static Point F2H = new Point(xF2H, yF2H);
        public static Point F2R = new Point(xF2R, yF2R);
        public static Point F1H = new Point(xF1H, yF1H);
        public static Point F1R = new Point(xF1R, yF1R);
        public static Point D2H = new Point(xD2H, yD2H);
        public static Point D2R = new Point(xD2R, yD2R);
        public static Point D1H = new Point(xD1H, yD1H);




        public static Point OPENZ = new Point(xOPEN, yEND);
        public static Point COOLZ = new Point(xCOOL, yEND);
        public static Point PRESSZ = new Point(xPH, yEND);
        public static Point F3HZ = new Point(xF3H, yEND);
        public static Point F3RZ = new Point(xF3R, yEND);
        public static Point F2HZ = new Point(xF2H, yEND);
        public static Point F2RZ = new Point(xF2R, yEND);
        public static Point F1HZ = new Point(xF1H, yEND);
        public static Point F1RZ = new Point(xF1R, yEND);
        public static Point D2HZ = new Point(xD2H, yEND);
        public static Point D2RZ = new Point(xD2R, yEND);

        public static Point[] D2SKIP =
             {
                 D2RZ,
                 D2R,
                 D2H,
                 F1R,
                 F1RZ
             };
        public static Point[] F1SKIP =
             {
                 F1RZ,
                 F1R,
                 F1H,
                 F2R,
                 F2RZ
             };
        public static Point[] F2SKIP =
             {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] PRESSSKIP =
             {
                 PRESSZ,
                 PRESS,
                 COOL,
                 COOLZ
               
             };
        public static Point[] COOLSKIP =
             {
                 COOLZ,
                 COOL,
                 OPEN,
                 OPENZ
               
             };
        public static Point[] contur =
             {
                 START,
                 END,
                 DOWN,
                 OPEN,
                 COOL,
                 PRESS,
                 F3H,
                 F3R,
                 F2H,
                 F2R,
                 F1H,
                 F1R,
                 D2H,
                 D2R,
                 D1H
             };

        //  Variables for vacuum line drawing
        public static int xstart; // start vacuum line in pixels
        public static int xstop; // end vacuum line in pixels
        public static float secPerDotVL; // seconds perDot in VL calculate 
        public static float gradPerDotVL; // gradus perDot in VL calculate 
        public static float restTimeVL; // rest time vacuum stop in VL calculate
        public static float curTempVL; // current temp in VL calculate
        public static float vacRunTempVL;
        public static float vacStopTempVL;
        public static int vModeVL; // vacuum mode in VL calculate
        public static int xposVL; // x position in VL calculate
        //       DEFINITIONS FOR vac_mode VARIABLE
        public const int VAC_RUN_WAIT_TEMP = 0;   // wait for vacuum run temperature
        public const int VAC_RUN_WAIT_TIME = 1;  // wait for vacuum run  delay time
        public const int VAC_STOP_WAIT_TEMP = 2;   // wait for vacuum stop temperature
        public const int VAC_STOP_WAIT_TIME = 3;   // wait for vacuum stop delay time
        public const int VAC_CLEAR = 4;  // pump NO , ventil YES
        public const int VAC_END = 5; // vacuum no present
        public const int YES = 1;
        public const int NO = 0;

        static int xVacStartSearch = -1;
        static int xVacEndSearch = -1;
        static int xVacStart = -1;
        static int xVacEnd = -1;
        static int tVacStartSearch = -1;
        static int tVacEndSearch = -1;
        static int xStep = -1;
        public static int outInt;
        public static E3xF3Program use = null;
        public static E3xF3Program copyProg;
        public static int errSum = 0;
        List<E3xF3Program> programPool = new List<E3xF3Program>();
        List<string> lineBuffer = new List<string>();
        static int selIndex = 0;
        public static List<string> patternErrors = new List<string>();
        public static string linePattern = "PxxxNaaaaaaaaaaaaaaaaaaaaaaaaAxxxxBxxxxCxxxDxxxxExxxxFxxxGxxxxHxxxxIxxxJxxxxKxxxxLxxxMxxxxNxxxxYxxxxPxxxxQxxxxRxxxxSxxxxTxxxxUxxxxVxxxxWxxxxXxxx#";
        public E3xF3ProgramEditorForm()
        {
            InitializeComponent();
        }
        void corectDrawParameters()
        {
            int yMax = pb.Size.Height;
            int xMax = pb.Size.Width;
            float pp = (float)(xMax - 20) / 12.0f;
            int xStep = (int)pp;
            pp = (float)(yMax - 20) / 9.0f;
            int yStep = (int)pp;
            xSTART = 10;  // point START
            ySTART = yMax - 10;

            xEND = xSTART + 12 * xStep;  // point END
            yEND = ySTART;

            xDOWN = xEND;  // point DOWN - table is down
            yDOWN = yEND - yStep;

            xOPEN = xEND - xStep;  // point OPEN - table start to open
            yOPEN = yDOWN - 6 * yStep;

            xCOOL = xOPEN - xStep;  // point COOL - cooling
            yCOOL = yOPEN - 2 * yStep;

            xPH = xCOOL - xStep;  // point PH - pressing hold
            yPH = yCOOL;

            xF3H = xPH - xStep;  // point F3H - FIRE3 hold
            yF3H = yCOOL;

            xF3R = xF3H - xStep;  // point F3R - FIRE3 rise
            yF3R = yF3H + 2 * yStep;

            xF2H = xF3R - xStep;  // point F2H - FIRE2 hold
            yF2H = yF3R;

            xF2R = xF2H - xStep;  // point F2R - FIRE2 rise
            yF2R = yF2H + 2 * yStep;

            xF1H = xF2R - xStep;  // point F1H - FIRE1 hold
            yF1H = yF2R;

            xF1R = xF1H - xStep;  // point F1R - FIRE1 rise
            yF1R = yF1H + 2 * yStep;

            xD2H = xF1R - xStep;  // point D2H - DRY2 hold
            yD2H = yF1R;

            xD2R = xD2H - xStep;  // point D2R - DRY2 rise
            yD2R = yD2H + 2 * yStep;

            xD1H = xD2R - xStep;  // point D1H - DRY1 hold
            yD1H = ySTART-yStep;

            START = new Point(xSTART, ySTART);
            END = new Point(xEND, yEND);
            DOWN = new Point(xDOWN, yDOWN);
            OPEN = new Point(xOPEN, yOPEN);
            COOL = new Point(xCOOL, yCOOL);
            PRESS = new Point(xPH, yPH);
            F3H = new Point(xF3H, yF3H);
            F3R = new Point(xF3R, yF3R);
            F2H = new Point(xF2H, yF2H);
            F2R = new Point(xF2R, yF2R);
            F1H = new Point(xF1H, yF1H);
            F1R = new Point(xF1R, yF1R);
            D2H = new Point(xD2H, yD2H);
            D2R = new Point(xD2R, yD2R);
            D1H = new Point(xD1H, yD1H);




            OPENZ = new Point(xOPEN, yEND);
            COOLZ = new Point(xCOOL, yEND);
            PRESSZ = new Point(xPH, yEND);
            F3HZ = new Point(xF3H, yEND);
            F3RZ = new Point(xF3R, yEND);
            F2HZ = new Point(xF2H, yEND);
            F2RZ = new Point(xF2R, yEND);
            F1HZ = new Point(xF1H, yEND);
            F1RZ = new Point(xF1R, yEND);
            D2HZ = new Point(xD2H, yEND);
            D2RZ = new Point(xD2R, yEND);
            D2SKIP = new Point[] {
                 D2RZ,
                 D2R,
                 D2H,
                 F1R,
                 F1RZ
             };

            F1SKIP = new Point[]
             {
                 F1RZ,
                 F1R,
                 F1H,
                 F2R,
                 F2RZ
             };
            F2SKIP = new Point[]
             {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
            PRESSSKIP = new Point[]
             {
                 PRESSZ,
                 PRESS,
                 COOL,
                 COOLZ
               
             };
            COOLSKIP = new Point[]
             {
                 COOLZ,
                 COOL,
                 OPEN,
                 OPENZ
               
             };
            contur = new Point[]
             {
                 START,
                 END,
                 DOWN,
                 OPEN,
                 COOL,
                 PRESS,
                 F3H,
                 F3R,
                 F2H,
                 F2R,
                 F1H,
                 F1R,
                 D2H,
                 D2R,
                 D1H
             };



        }
        void makeActiveList(int num)
        {
            this.listBoxSourcePrograms.Items.Clear();
            foreach (E3xF3Program prg in programPool)
            {

                this.listBoxSourcePrograms.Items.Add(prg);


            }

            if (this.listBoxSourcePrograms.Items.Count != 0)
            {
                try
                {
                    this.listBoxSourcePrograms.SelectedIndex = num;
                }
                catch
                {
                    int j = this.listBoxSourcePrograms.Items.Count;
                    this.listBoxSourcePrograms.SelectedIndex = j - 1;
                }
            }
            else
            {
                this.listBoxSourcePrograms.SelectedIndex = -1;
            }


        }
        private void errorProgramCheck(string line, int num)
        {
            int i;
            int p;
            int errSum = 0;
            for (i = 0; i < line.Length; i++)
            {
                p = line[i];
                if (p == '*') break;
                if (linePattern[i] == 'x')
                {
                    if ((p < 0x30) || (p > 0x39)) errSum++;
                    continue;
                }
                if (linePattern[i] == 'a')
                {

                    continue;
                }
                else if (p == linePattern[i]) continue;
                errSum++;

            }
            if (errSum != 0)
            {
                patternErrors.Add("line" + string.Format("{0:D3}", num) + " : " + line);
            }
        }
        int checkAll()
        {
            errSum = 0;
            buttonSave.Visible = false;
            foreach (E3xF3Program pp in programPool)
            {
                pp.checkProgram();
                errSum = errSum + pp.errors.Count;
            }
            if (errSum == 0)
            {
                buttonSave.Visible = true;
            }
            return errSum;
        }
        public static string timeToString(int time)
        {
            return String.Format("{0:D2}:{1:D2}", time / 60, time % 60);
        }
        private void FileOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Read user programs from file :";
            openFileDialog1.Filter = "All Files|*.*";
            String line = null;
            lineBuffer.Clear();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (!line.StartsWith("$"))
                        {
                            lineBuffer.Add(line);
                        }
                    }
                }
                int lineNumber = 1;
                foreach (string line1 in lineBuffer)
                {
                    if (line1.StartsWith("$"))
                    {
                        break;
                    }
                    errorProgramCheck(line1, lineNumber);
                    lineNumber++;


                }
                if (patternErrors.Count != 0)
                {
                    PatterErrorsForm pet = new PatterErrorsForm();
                    pet.ShowDialog();
                    this.Close();
                }
                programPool.Clear();
                foreach (string linex in lineBuffer)
                {
                    E3xF3Program np = new E3xF3Program(linex);
                    programPool.Add(np);
                }
                checkAll();
                makeActiveList(0);
                buttonCopy.Visible = true;
                button1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = true;
                textBoxCopy.Visible = true;
                textBoxErr.Visible = true;
                cbC1.Visible = true;
                cbDR1.Visible = true;
                cbPR.Visible = true;
                cbF1.Visible = true;
                cbF2.Visible = true;
                cbMode.Visible = true;
                cbMode.Checked = true;
                textBoxCopy.Clear();
                copyProg = null;
            }


        }
        // ********************************************************************************

        int testVL() // return YES if VL calculate is OK
        {
            curTempVL = curTempVL + gradPerDotVL;
            switch (vModeVL)
            {
                case VAC_RUN_WAIT_TEMP:
                    if (curTempVL >= vacRunTempVL)
                    {
                        vModeVL = VAC_STOP_WAIT_TEMP;
                        xstart = xposVL;

                    }
                    break;
                case VAC_STOP_WAIT_TEMP:
                    if (curTempVL >= vacStopTempVL)
                    {
                        vModeVL = VAC_STOP_WAIT_TIME;
                    }
                    break;
                case VAC_STOP_WAIT_TIME:
                    restTimeVL = restTimeVL - secPerDotVL;
                    if (restTimeVL < 0.0)
                    {
                        xstop = xposVL;
                        vModeVL = VAC_END;
                        return YES;
                    }
                    break;
                case VAC_END:
                    return YES;
            }
            return NO;
        }
        // ********************************************************************************

        void calculateVL() //calculate xstart and xstop for draw vacuum line
        {
            int cTemp;
            float fTemp = (float)0.0;
            xstart = 0;
            xstop = 0;
            vacRunTempVL = (float)use.VRTEMP;
            vacStopTempVL = (float)use.VSTEMP;
            restTimeVL = (float)use.VSTIME;
            if (use.skipPress == false)
            {
                //  prdigit(345,3);
                xstart = xF1R;
                xstop = xCOOL;
                return;
            }
            cTemp = use.ETEMP;
            if (use.skipDR2 == false)
            {
                cTemp = use.DR2TEMP;
            }
            curTempVL = (float)cTemp;
            vModeVL = VAC_RUN_WAIT_TEMP;
            /*
            fTemp = 0.0;
            if (skipF1 == NO) {
                fTemp = fTemp + ((float) (F1TEMP - cTemp)) / ((float) F1RATE / 60.0);
                fTemp = fTemp + (float) F1TIME;
                cTemp = F1TEMP;
            }
            if (skipF2 == NO) {
                fTemp = fTemp + ((float) (F2TEMP - cTemp)) / ((float) F2RATE / 60.0);
                fTemp = fTemp + (float) F2TIME;
                cTemp = F2TEMP;
            }
            fTemp = fTemp + ((float) (F3TEMP - cTemp)) / ((float) F3RATE / 60.0);
            fTemp = fTemp + (float) F3TIME;
            if (PRESS_FL == YES) {
                cTemp = xPH;
            }
            else
            {
                cTemp=xCOOL;
            }
            secPerDotVL = fTemp / ((float) (cTemp - xF1R));
                 textPosition(300,200);
                 prdigit((uint)(secPerDotVL*1000.0),5);
             */
            if (use.skipF1 == false)
            {
                fTemp = (float)use.F1TEMP - curTempVL;
                gradPerDotVL = fTemp / ((float)(xF1H - xF1R));
                fTemp = ((float)(use.F1TEMP - cTemp)) / ((float)use.F1RATE / (float)60.0);
                secPerDotVL = fTemp / ((float)(xF1H - xF1R));
                // textPosition(300, 200);
                //  prdigit((uint) (gradPerDotVL * 1000.0), 5);
                for (xposVL = xF1R; xposVL <= xF1H; xposVL++)
                {
                    if (testVL() == YES) return;
                }
                gradPerDotVL = (float)0.0;
                fTemp = (float)use.F1TIME;
                secPerDotVL = fTemp / ((float)(xF2R - xF1H));
                for (xposVL = xF1H; xposVL <= xF2R; xposVL++)
                {
                    if (testVL() == YES) return;

                }
                curTempVL = (float)use.F1TEMP;
            }
            if (use.skipF2 == false)
            {
                fTemp = (float)use.F2TEMP - curTempVL;
                gradPerDotVL = fTemp / ((float)(xF2H - xF2R));
                // textPosition(300, 200);
                //  prdigit((uint) (gradPerDotVL * 1000.0), 5);
                for (xposVL = xF2R; xposVL <= xF2H; xposVL++)
                {
                    if (testVL() == YES) return;
                }
                gradPerDotVL = (float)0.0;
                fTemp = (float)use.F2TIME;
                secPerDotVL = fTemp / ((float)(xF3R - xF2H));
                for (xposVL = xF2H; xposVL <= xF3R; xposVL++)
                {
                    if (testVL() == YES) return;

                }
                curTempVL = (float)use.F2TEMP;

            }
            {
                fTemp = (float)use.F3TEMP - curTempVL;
                gradPerDotVL = fTemp / ((float)(xF3H - xF3R));
                // textPosition(300, 200);
                //  prdigit((uint) (gradPerDotVL * 1000.0), 5);
                for (xposVL = xF3R; xposVL <= xF3H; xposVL++)
                {
                    if (testVL() == YES) return;
                }

                cTemp = xPH;

                gradPerDotVL = (float)0.0;
                fTemp = (float)use.F3TIME;
                secPerDotVL = fTemp / ((float)(cTemp - xF3H));
                for (xposVL = xF3H; xposVL <= cTemp; xposVL++)
                {
                    if (testVL() == YES) return;

                }
                curTempVL = (float)use.F2TEMP;
            }
            if (vModeVL == VAC_RUN_WAIT_TEMP)
            {
                xstart = 0;
                xstop = 0;
                return;
            }
            if (vModeVL == VAC_STOP_WAIT_TIME)
            {
                xstop = xposVL;
                return;
            }
            if (vModeVL == VAC_STOP_WAIT_TEMP)
            {
                xstop = xposVL;
                return;
            }

        }


        // ********************************************************************************
        // ********************************************************************************
        private void printData(E3xF3Program up)
        {
            if (up.cur_prog_err == true)
            {
                this.button_cur_prog.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_cur_prog.ForeColor = System.Drawing.Color.Black;
            }
            this.button_cur_prog.Text = "prog : " + string.Format("{0:D3}", up.cur_prog);
            if (up.name_err == true)
            {
                this.button_name.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_name.ForeColor = System.Drawing.Color.Black;
            }
            this.button_name.Text = "Name : " + up.nameToString();

            if (up.IDLETEMP_err == true)
            {
                this.button_IDLETEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_IDLETEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_IDLETEMP.Text = "IDLETEMP : " + string.Format("{0:D4}", up.IDLETEMP);
            if (up.ETEMP_err == true)
            {
                this.button_ENTRYTEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_ENTRYTEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_ENTRYTEMP.Text = "ENTRYTEMP : " + up.ETEMP;

            if (up.PREDRYTIME_err == true)
            {
                this.button_PREDRYTIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_PREDRYTIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_PREDRYTIME.Text = "PREDRYTIME : " + timeToString(up.PREDRYTIME);



            if (up.DR1TIME_err == true)
            {
                this.button_CLOSE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_CLOSE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_CLOSE.Text = "DRYTIME : " + timeToString(up.DR1TIME);




            if (up.C2TIME_err == true)
            {
                this.button_OPEN.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_OPEN.ForeColor = System.Drawing.Color.Black;
            }
            this.button_OPEN.Text = "OPENTIME : " + timeToString(up.C2TIME);



            if (up.DR2RATE_err == true)
            {
                this.button_DR1RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_DR1RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_DR1RATE.Text = "DR1RATE : " + up.DR2RATE;


            if (up.DR2TEMP_err == true)
            {
                this.button_DR1TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_DR1TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_DR1TEMP.Text = "DR1TEMP : " + up.DR2TEMP;


            if (up.DR2TIME_err == true)
            {
                this.button_DR1TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_DR1TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_DR1TIME.Text = "DR1TIME : " + timeToString(up.DR2TIME);


            if (up.F1RATE_err == true)
            {
                this.button_F1RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1RATE.Text = "F1RATE : " + up.F1RATE;


            if (up.F1TEMP_err == true)
            {
                this.button_F1TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1TEMP.Text = "F1TEMP : " + up.F1TEMP;


            if (up.F1TIME_err == true)
            {
                this.button_F1TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1TIME.Text = "F1TIME : " + timeToString(up.F1TIME);


            if (up.F2RATE_err == true)
            {
                this.button_F2RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2RATE.Text = "F2RATE : " + up.F2RATE;


            if (up.F2TEMP_err == true)
            {
                this.button_F2TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2TEMP.Text = "F2TEMP : " + up.F2TEMP;


            if (up.F2TIME_err == true)
            {
                this.button_F2TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2TIME.Text = "F2TIME : " + timeToString(up.F2TIME);


            if (up.F3RATE_err == true)
            {
                this.button_F3RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3RATE.Text = "F3RATE : " + up.F3RATE;


            if (up.F3TEMP_err == true)
            {
                this.button_F3TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3TEMP.Text = "F3TEMP : " + up.F3TEMP;


            if (up.F3TIME_err == true)
            {
                this.button_F3TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3TIME.Text = "F3TIME : " + timeToString(up.F3TIME);


            if (up.PTIME_err == true)
            {
                this.button_PRESSTIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_PRESSTIME.ForeColor = System.Drawing.Color.Green;
            }
            this.button_PRESSTIME.Text = "PRESSTIME : " + timeToString(up.PTIME);



            if (up.C1TEMP_err == true)
            {
                this.button_COOLTEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_COOLTEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_COOLTEMP.Text = "COOLTEMP : " + up.C1TEMP;

            if (up.C1TIME_err == true)
            {
                this.button_COOLTIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_COOLTIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_COOLTIME.Text = "COOLTIME : " + timeToString(up.C1TIME);


            if (up.VRTEMP_err == true)
            {
                this.button_VRTEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_VRTEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_VRTEMP.Text = "VAC RUN TEMP : " + up.VRTEMP;




            if (up.VSTEMP_err == true)
            {
                this.button_VSTEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_VSTEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_VSTEMP.Text = "VAC STOP TEMP : " + up.VSTEMP;

            if (up.VSTIME_err == true)
            {
                this.button_VSTIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_VSTIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_VSTIME.Text = "VAC STOP TIME : " + timeToString(up.VSTIME);

            this.textBoxErr.Clear();
            foreach (string s in up.errors)
            {
                textBoxErr.AppendText(s + "\r\n");
            }

            if (up.skipDR2) cbDR1.Checked = true;
            else cbDR1.Checked = false;

            if (up.skipF1) cbF1.Checked = true;
            else cbF1.Checked = false;

            if (up.skipF2) cbF2.Checked = true;
            else cbF2.Checked = false;

            if (up.skipPress) cbPR.Checked = true;
            else cbPR.Checked = false;

            if (up.skipCool) cbC1.Checked = true;
            else cbC1.Checked = false;


            button_cur_prog.Visible = true;
            button_name.Visible = true;
            button_IDLETEMP.Visible = true;
            button_ENTRYTEMP.Visible = true;
            button_PREDRYTIME.Visible = true;
            button_OPEN.Visible = true;
            button_CLOSE.Visible = true;
            button_DR1RATE.Visible = true;
            button_DR1TEMP.Visible = true;
            button_DR1TIME.Visible = true;
            button_F1RATE.Visible = true;
            button_F1TEMP.Visible = true;
            button_F1TIME.Visible = true;
            button_F2RATE.Visible = true;
            button_F2TEMP.Visible = true;
            button_F2TIME.Visible = true;
            button_F3RATE.Visible = true;
            button_F3TEMP.Visible = true;
            button_F3TIME.Visible = true;
            button_PRESSTIME.Visible = true;
            button_COOLTEMP.Visible = true;
            button_COOLTIME.Visible = true;
            button_VRTEMP.Visible = true;
            button_VSTEMP.Visible = true;
            button_VSTIME.Visible = true;

            textBoxErr.Visible = true;
            pb.Visible = true;
            redraw();
        }
        private void listBoxSourcePrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

            selIndex = listBoxSourcePrograms.SelectedIndex;
            //   E3xF3Program use = (E3xF3Program)listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex];
            use = E3xF3Program.clone((E3xF3Program)listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            printData(use);

        }
        private void noVisualAll()
        {
            button_cur_prog.Visible = false;
            button_name.Visible = false;
            button_IDLETEMP.Visible = false;
            button_ENTRYTEMP.Visible = false;
            button_PREDRYTIME.Visible = false;
            button_OPEN.Visible = false;
            button_CLOSE.Visible = false;
            button_DR1RATE.Visible = false;
            button_DR1TEMP.Visible = false;
            button_DR1TIME.Visible = false;
            button_F1RATE.Visible = false;
            button_F1TEMP.Visible = false;
            button_F1TIME.Visible = false;
            button_F2RATE.Visible = false;
            button_F2TEMP.Visible = false;
            button_F2TIME.Visible = false;
            button_F3RATE.Visible = false;
            button_F3TEMP.Visible = false;
            button_F3TIME.Visible = false;
            button_PRESSTIME.Visible = false;
            button_COOLTEMP.Visible = false;
            button_COOLTIME.Visible = false;

            button_VRTEMP.Visible = false;
            button_VSTEMP.Visible = false;
            button_VSTIME.Visible = false;
            textBoxErr.Visible = false;
            buttonSave.Visible = false;

            buttonCopy.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            textBoxCopy.Visible = false;

            textBoxErr.Visible = false;
            cbC1.Visible = false;
            cbDR1.Visible = false;
            cbPR.Visible = false;
            cbF1.Visible = false;
            cbF2.Visible = false;
            cbMode.Visible = false;
            pb.Visible = false;

        }

        private void E3xF3ProgramEditorForm_Load(object sender, EventArgs e)
        {
            noVisualAll();
        }
        void restart()
        {
            programPool[selIndex] = use;
            checkAll();
            makeActiveList(selIndex);
        }
        private void button_name_Click(object sender, EventArgs e)
        {
            EditNameForm enf = new EditNameForm();
            enf.ShowDialog();
            restart();
        }

        private void button_IDLETEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  IDLE TEMPERATURE";
            edi.condition = "IDLETEMP < 150 || IDLETEMP > ETEMP-20";
            edi.razred = 4;
            edi.dlim = 150;
            edi.ulim = use.ETEMP - 20;
            edi.value = use.IDLETEMP;
            edi.ShowDialog();
            use.IDLETEMP = outInt;
            restart();
        }

        private void button_cur_prog_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  PROGRAM   NUMBER";
            edi.condition = "PROGRAM NUMBER > 250";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 250;
            edi.value = use.cur_prog;
            edi.ShowDialog();
            use.cur_prog = outInt;
            restart();
        }

        private void button_ENTRYTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  ENTRY TEMPERATURE";
            edi.condition = "ETEMP < IDLETEMP + 20||ETEMP > DR1TEMP - 20(750)";
            edi.razred = 4;
            edi.dlim = use.IDLETEMP + 20;
            if (use.DR2TEMP - 20 < 750)
            {
                edi.ulim = use.DR2TEMP - 20;
            }
            else
            {
                edi.ulim = 750;
            }
            edi.value = use.ETEMP;
            edi.ShowDialog();
            use.ETEMP = outInt;
            restart();
        }

        private void button_PREDRYTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  PREDRY   TIME";
            edi.condition = "PREDRYTIME < 00:00 || PREDRYTIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.PREDRYTIME;
            edi.ShowDialog();
            use.PREDRYTIME = outInt;
            restart();
        }

        private void button_CLOSE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  DRY   TIME";
            edi.condition = "DRY TIME < 00:05 || DRY TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 5;
            edi.ulim = 3599;
            edi.value = use.DR1TIME;
            edi.ShowDialog();
            use.DR1TIME = outInt;
            restart();
        }

        private void button_OPEN_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  OPEN   TIME";
            edi.condition = "OPEN TIME < 00:05 || OPEN TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 5;
            edi.ulim = 3599;
            edi.value = use.C2TIME;
            edi.ShowDialog();
            use.C2TIME = outInt;
            restart();
        }

        private void button_DR1TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  DRY1   TIME";
            edi.condition = "DRY1 TIME < 00:00 || DRY1 > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.DR2TIME;
            edi.ShowDialog();
            use.DR2TIME = outInt;
            restart();
        }

        private void button_F1TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE1   TIME";
            edi.condition = "FIRE1 TIME < 00:00 || FIRE1 > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.F1TIME;
            edi.ShowDialog();
            use.F1TIME = outInt;
            restart();
        }

        private void button_F2TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE2   TIME";
            edi.condition = "FIRE2 TIME < 00:00 || FIRE2 > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.F2TIME;
            edi.ShowDialog();
            use.F2TIME = outInt;
            restart();
        }

        private void button_F3TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE3   TIME";
            edi.condition = "FIRE3 TIME < 00:00 || FIRE3 TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.F3TIME;
            edi.ShowDialog();
            use.F3TIME = outInt;
            restart();
        }

        private void button_PRESSTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  PRESS   TIME";
            edi.condition = "PRESS TIME < 02:00 || PRESS TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 120;
            edi.ulim = 3599;
            edi.value = use.PTIME;
            edi.ShowDialog();
            use.PTIME = outInt;
            restart();
        }

        private void button_COOLTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  COOL   TIME";
            edi.condition = "COOL TIME < 00:00 || COOL TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.C1TIME;
            edi.ShowDialog();
            use.C1TIME = outInt;
            restart();
        }

        private void button_VSTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  VAC STOP   TIME";
            edi.condition = "VAC STOP TIME < 00:00 || VAC STOP TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            edi.value = use.VSTIME;
            edi.ShowDialog();
            use.VSTIME = outInt;
            restart();
        }

        private void button_DR1RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  DRY1 RATE";
            edi.condition = "30 < DR1RATE < 200";
            edi.razred = 3;
            edi.dlim = 30;
            edi.ulim = 200;
            edi.value = use.DR2RATE;
            edi.ShowDialog();
            use.DR2RATE = outInt;
            restart();
        }

        private void button_F1RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE1 RATE";
            edi.condition = "30 < F1RATE < 200";
            edi.razred = 3;
            edi.dlim = 30;
            edi.ulim = 200;
            edi.value = use.F1RATE;
            edi.ShowDialog();
            use.F1RATE = outInt;
            restart();
        }

        private void button_F2RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE2 RATE";
            edi.condition = "30 < F2RATE < 200";
            edi.razred = 3;
            edi.dlim = 30;
            edi.ulim = 200;
            edi.value = use.F2RATE;
            edi.ShowDialog();
            use.F2RATE = outInt;
            restart();
        }

        private void button_F3RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE3 RATE";
            edi.condition = "30 < F3RATE < 200";
            edi.razred = 3;
            edi.dlim = 30;
            edi.ulim = 200;
            edi.value = use.F3RATE;
            edi.ShowDialog();
            use.F3RATE = outInt;
            restart();
        }

        private void button_DR1TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  DRY1 TEMPERATURE";
            edi.condition = "DR1TEMP < ETEMP + 20 || DR1TEMP > F1TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.ETEMP + 20;
            edi.ulim = use.F1TEMP - 20;
            edi.value = use.DR2TEMP;
            edi.ShowDialog();
            use.DR2TEMP = outInt;
            restart();
        }

        private void button_F1TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE1 TEMPERATURE";
            edi.condition = "F1TEMP < DR1TEMP + 20 || F1TEMP > F2TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.DR2TEMP + 20;
            edi.ulim = use.F2TEMP - 20;
            edi.value = use.F1TEMP;
            edi.ShowDialog();
            use.F1TEMP = outInt;
            restart();
        }

        private void button_F2TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE2 TEMPERATURE";
            edi.condition = "F2TEMP < F1TEMP + 20 || F2TEMP > F3TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.F1TEMP + 20;
            edi.ulim = use.F3TEMP - 20;
            edi.value = use.F2TEMP;
            edi.ShowDialog();
            use.F2TEMP = outInt;
            restart();
        }

        private void button_F3TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE3 TEMPERATURE";
            edi.condition = "F3TEMP < F2TEMP + 20 || F3TEMP > 1150";
            edi.razred = 4;
            edi.dlim = use.F2TEMP + 20;
            edi.ulim = 1150;
            edi.value = use.F3TEMP;
            edi.ShowDialog();
            use.F3TEMP = outInt;
            restart();
        }

        private void button_VRTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  VAC RUN TEMPERATURE";
            edi.condition = "VRTEMP > 1250";
            edi.razred = 4;
            edi.dlim = 0;
            edi.ulim = 1250;
            edi.value = use.VRTEMP;
            edi.ShowDialog();
            use.VRTEMP = outInt;
            restart();
        }

        private void button_VSTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  VAC STOP TEMPERATURE";
            edi.condition = "VSTEMP > 1250";
            edi.razred = 4;
            edi.dlim = 0;
            edi.ulim = 1250;
            edi.value = use.VSTEMP;
            edi.ShowDialog();
            use.VSTEMP = outInt;
            restart();
        }

        private void button_COOLTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL TEMPERATURE";
            edi.condition = "CTEMP < 300 || CTEMP > 1150  || CTEMP>F3TEMP";
            edi.razred = 4;
            edi.dlim = 300;
            edi.ulim = use.F3TEMP;
            edi.value = use.C1TEMP;
            edi.ShowDialog();
            use.C1TEMP = outInt;
            restart();
        }

        private void cbDR1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbDR1.Checked) use.skipDR2 = true;
            else use.skipDR2 = false;
            restart();
        }

        private void cbF1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF1.Checked) use.skipF1 = true;
            else use.skipF1 = false;
            restart();
        }

        private void cbF2_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF2.Checked) use.skipF2 = true;
            else use.skipF2 = false;
            restart();
        }

        private void cbPR_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPR.Checked) use.skipPress = true;
            else use.skipPress = false;
            restart();
        }

        private void cbC1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbC1.Checked) use.skipCool = true;
            else use.skipCool = false;
            restart();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = " PRESSPRO file save as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = saveFileDialog1.FileName;
                StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                using (writer)
                {
                    foreach (E3xF3Program vr in programPool)
                    {
                        writer.WriteLine(vr.getTextLine());
                    }
                }
            }
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            copyProg = E3xF3Program.clone(use);
            textBoxCopy.Clear();
            textBoxCopy.AppendText(copyProg.ToString());
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            programPool.Insert(selIndex, copyProg);
            checkAll();
            makeActiveList(selIndex);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            programPool[selIndex] = copyProg;
            checkAll();
            makeActiveList(selIndex);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            int ja = selIndex + 1;
            programPool.Insert(ja, copyProg);
            checkAll();
            makeActiveList(ja);
        }
        void redraw()
        {
            pb.Refresh();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            programPool.RemoveAt(selIndex);
            checkAll();
            makeActiveList(selIndex);
        }
        // ***************************************************************************** */

        private int rise_time_calc(int delta, int rate) // return rise time
        // in seconds
        // delta - temp. interval , rate  gradusi/min
        {
            float qqq;
            qqq = ((float)delta * 60.0f) / ((float)rate);

            return (int)qqq;
        }

        // ***************************************************************************** */
        string time_adjust() // program execution time adjust
        {
            int progtime, base_temp;
            progtime = 0;
            base_temp = use.ETEMP;
            progtime = progtime + use.PREDRYTIME;
            progtime = progtime + use.DR1TIME;

            if (use.skipDR2 == false)
            {
                progtime = progtime + rise_time_calc(use.DR2TEMP - base_temp, use.DR2RATE);
            }

            if (use.skipDR2 == false)
            {
                progtime = progtime + use.DR2TIME;
                base_temp = use.DR2TEMP;
            }

            if (use.skipF1 == false)
            {
                progtime = progtime + rise_time_calc(use.F1TEMP - base_temp, use.F1RATE);
            }

            if (use.skipF1 == false)
            {
                progtime = progtime + use.F1TIME;
                base_temp = use.F1TEMP;
            }

            if (use.skipF2 == false)
            {
                progtime = progtime + rise_time_calc(use.F2TEMP - base_temp, use.F2RATE);
            }


            if (use.skipF2 == false)
            {
                progtime = progtime + use.F2TIME;
                base_temp = use.F2TEMP;
            }

            progtime = progtime + rise_time_calc(use.F3TEMP - base_temp, use.F3RATE);

            progtime = progtime + use.F3TIME;
            base_temp = use.F3TEMP;

            if (use.skipPress == false) progtime = progtime + use.PTIME + 25;

            if (use.skipCool == false)
            {
                progtime = progtime + use.C1TIME;
            }

            progtime = progtime + use.C2TIME;
            string l = "";
            int hour, min, sec;
            hour = progtime / 3600;
            sec = progtime % 3600;
            min = sec / 60;
            sec = sec % 60;
            return String.Format("{0:D2}:{1:D2}:{2:D2}", hour, min, sec);


        }

        // ***************************************************************************** */
        // ***************************************************************************** */
        private void pb_Paint(object sender, PaintEventArgs e)
        {
            if (use == null) return;
            if (cbMode.Checked == true)
            {
                corectDrawParameters();
                Graphics g = e.Graphics;
                if (use.errors.Count != 0) return;
                SolidBrush brush = new SolidBrush(Color.FromArgb(253, 198, 19));
                if (use.skipDR2 == true)
                {
                    e.Graphics.FillPolygon(brush, D2SKIP);
                }

                if (use.skipF1 == true)
                {
                    e.Graphics.FillPolygon(brush, F1SKIP);
                }
                if (use.skipF2 == true)
                {
                    e.Graphics.FillPolygon(brush, F2SKIP);
                }
                if (use.skipCool == true)
                {
                    e.Graphics.FillPolygon(brush, COOLSKIP);
                }
                if (use.skipPress == true)
                {
                    e.Graphics.FillPolygon(brush, PRESSSKIP);
                }

                //      Pen pp = new Pen(Color.Gray);
                //      pp.Width = 6;
                //      g.DrawLine(pp, use.VRTEMP, 10, use.VSTEMP, 10);
                // Create pen.
                Pen blackPen = new Pen(Color.Black, 3);



                // Draw polygon curve to screen.
                e.Graphics.DrawPolygon(blackPen, contur);

                blackPen.Dispose();
                brush.Dispose();
                Pen redkPen = new Pen(Color.Red, 6);
                g.DrawLine(redkPen, PRESS, COOL);
                redkPen.Dispose();

                Point a = new Point((xPH + xCOOL) / 2 - 5, yPH + 3);
                Point b = new Point((xPH + xCOOL) / 2 + 5, yPH + 3);
                Point c = new Point((xPH + xCOOL) / 2, yPH + 15);
                Point[] redt =
             {
                 a,
                 b,
                 c
                
               
             };
                SolidBrush brushR = new SolidBrush(Color.Red);
                e.Graphics.FillPolygon(brushR, redt);
                brushR.Dispose();
                calculateVL();
                // Create string to draw.
                String drawString = time_adjust();

                // Create font and brush.
                Font drawFont = new Font("Arial", 12);
                SolidBrush drawBrush = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                PointF drawPoint = new PointF(20, 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                if (xstart <= 10 || xstop <= 10) return;
                Pen bluePen = new Pen(Color.Blue, 3);
                g.DrawLine(bluePen, xstart, yEND + 10, xstart, yPH - 10);
                g.DrawLine(bluePen, xstop, yEND + 10, xstop, yPH - 10);
                //  drawRectangle(xstart, xstop, yEND + 5, yEND + 10, color_blue, FILL);
                //  drawLine(xstart, xstart, yPH, yEND + 10, color_blue);
                //  drawLine(xstop, xstop, yPH, yEND + 10, color_blue);
                Pen bigPen = new Pen(Color.Blue, 8);
                g.DrawLine(bigPen, xstart, yEND - 10, xstop, yEND - 10);
                bluePen.Dispose();
                bigPen.Dispose();


            }
            else
            {
                Graphics g = e.Graphics;
                if (use.errors.Count != 0) return;
                float xSections = 5.0f;
                float ySections = 1.0f;
                if (!use.skipDR2)
                {
                    xSections = xSections + 2.0f;
                    ySections = ySections + 1.0f;
                }
                if (!use.skipF1)
                {
                    xSections = xSections + 2.0f;
                    ySections = ySections + 1.0f;
                }
                if (!use.skipF2)
                {
                    xSections = xSections + 2.0f;
                    ySections = ySections + 1.0f;
                }
                if (!use.skipPress)
                {
                    xSections = xSections + 1.0f;
                    //  ySections = ySections + 1;
                }
                if (!use.skipCool)
                {
                    xSections = xSections + 1.0f;
                    //  ySections = ySections + 1;
                }
                int yMax = pb.Size.Height;
                int xMax = pb.Size.Width;
                xStep = (int)((xMax - 10) / xSections);
                int yStep = (int)((yMax - 10) / ySections);

                int x = 5; // draw oredry
                int y = yMax - 5;
                int xEnd = x + xStep;
                int yEnd = y;
                Pen pp = new Pen(Color.Gray);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                String drawString = "PREDRY";

                // Create font and brush.
                Font drawFont = new Font("Arial", 12);
                SolidBrush drawBrush = new SolidBrush(Color.Gray);

                // Create point for upper-left corner of drawing.
                PointF drawPoint = new PointF(x + 10, y - 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();

                pp.Dispose();

                x = xEnd;
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y;
                pp = new Pen(Color.Black);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                drawString = "DRY";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 10, y - 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();


                xVacStartSearch = xEnd;
                xVacEndSearch = -1;
                xVacStart = -1;
                xVacEnd = -1;
                tVacStartSearch = use.ETEMP;
                tVacEndSearch = use.F1TEMP;
                if (!use.skipDR2)
                {
                    x = xEnd; // dry2 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.Cyan);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // dry2 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    xVacStartSearch = xEnd;
                    tVacStartSearch = use.DR2TEMP;


                    // Create string to draw.
                    drawString = "DRY1";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Cyan);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                if (!use.skipF1)
                {
                    x = xEnd; // fire1 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.LightPink);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // fire1 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    //       xVacStartSearch = xEnd;
                    //       tVacStartSearch = use.upi.fire1Temp;
                    // Create string to draw.
                    drawString = "FIRE1";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.LightPink);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                if (!use.skipF2)
                {
                    x = xEnd; // fire2 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.Green);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // fire1 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    //       xVacStartSearch = xEnd;
                    //       tVacStartSearch = use.upi.fire1Temp;
                    // Create string to draw.
                    drawString = "FIRE2";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Green);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                x = xEnd; // fire3 rise
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y - yStep;
                pp = new Pen(Color.Red);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                //     pp.Dispose();

                x = xEnd; // fire2 hold
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y;
                //    pp = new Pen(Color.Cyan);
                //    pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);

                xVacEndSearch = xEnd;


                // Create string to draw.
                drawString = "FIRE3";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.Red);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 10, y + 10);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();
                if (!use.skipPress)
                {


                    x = xEnd; // press hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    pp = new Pen(Color.RoyalBlue);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    xVacEndSearch = xEnd;
                    // Create string to draw.
                    drawString = "PRESS";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.RoyalBlue);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y + 10);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                if (!use.skipCool)
                {
                    x = xEnd; // cool1 fall
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y + (int)(yStep * 0.5f);
                    pp = new Pen(Color.Purple);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    // Create string to draw.
                    drawString = "COOL";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Purple);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 25, y - 5);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();


                }
                x = xEnd; // open
                y = yEnd;
                xEnd = x + xStep;
                yEnd = yMax - 5;
                pp = new Pen(Color.LightGreen);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                drawString = "OPEN";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.LightGreen);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 20, y - 5);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();

                // Create string to draw.
                String drawString1 = time_adjust();

                // Create font and brush.
                Font drawFont1 = new Font("Arial", 12);
                SolidBrush drawBrush1 = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                PointF drawPoint1 = new PointF(20, 20);

                // Draw string to screen.
                g.DrawString(drawString1, drawFont1, drawBrush1, drawPoint1);
                drawBrush1.Dispose();


                //  draw vacuum line here

                if (!use.skipPress)
                {
                    xVacEnd = xVacEndSearch;
                    xVacStart = xVacStartSearch;
                }
                else if (use.VRTEMP > use.F3TEMP)
                {
                    return;
                }
                else
                {
                    //   xVacEnd = xVacEndSearch;
                    //   xVacStart = xVacStartSearch;
                    makeVacuum();

                }


                drawVacLine(g);

            }
        }

        private void cbMode_CheckedChanged(object sender, EventArgs e)
        {
            printData(use);
        }
        void drawVacLine(Graphics g)  // draw vac line from xVacStart to xVacEnd
        {
            if (xVacStart < 0 || xVacEnd < 0) return;
            int yMax = pb.Size.Height;
            Pen pp = new Pen(Color.Black);
            pp.Width = 2;
            g.DrawLine(pp, xVacStart, 5, xVacStart, yMax - 5);
            g.DrawLine(pp, xVacEnd, 5, xVacEnd, yMax - 5);
            pp.Width = 8;
            g.DrawLine(pp, xVacStart, yMax - 15, xVacEnd, yMax - 15);
            pp.Dispose();
            /*
            string drawString = tVacStartSearch.ToString();

            // Create font and brush.
            Font drawFont = new Font("Arial", 12);
            SolidBrush drawBrush = new SolidBrush(Color.Black);

            // Create point for upper-left corner of drawing.
            PointF drawPoint = new PointF(20, 20);

            // Draw string to screen.
            g.DrawString(drawString, drawFont, drawBrush, drawPoint);
            drawBrush.Dispose();
             */
            // pp.Dispose();

        }
        static int vacMode;
        static int xCur;
        static float tCur;
        static float clock;
        static float clockLimit;
        void rise(int startT, int endT, int rate)
        {
            int j;
            float time = ((float)endT - (float)startT) / ((float)rate / 60.0f);
            float deltaTime = time / xStep;
            float deltaTemp = ((float)endT - (float)startT) / xStep;
            for (j = 0; j < xStep; j++)
            {
                tCur = tCur + deltaTemp;
                xCur++;
                clock = clock + deltaTime;
                vacControl();
            }
        }
        void hold(int startT, int timeT)
        {
            int j;
            float time = (float)timeT;
            float deltaTime = time / xStep;
            for (j = 0; j < xStep; j++)
            {
                tCur = startT;
                xCur++;
                clock = clock + deltaTime;
                vacControl();
            }
        }
        void vacControl()
        {
            if (vacMode == 0)
            {
                if (tCur > (float)use.VRTEMP)
                {
                    vacMode = 1;
                    clockLimit = clock + 0;
                }
            }
            else if (vacMode == 1)
            {
                if (clock > clockLimit)
                {
                    xVacStart = xCur;
                    vacMode = 2;
                }
            }
            else if (vacMode == 2)
            {
                if (tCur > (float)use.VSTEMP)
                {
                    vacMode = 3;
                    clockLimit = clock + (float)use.VSTIME;
                }
            }
            else if (vacMode == 3)
            {
                if (clock > clockLimit)
                {
                    xVacEnd = xCur;
                    vacMode = 5;
                }
            }
            else
            {
            }
        }
        void makeVacuum()
        {
            vacMode = 0;
            xCur = xVacStartSearch;
            tCur = tVacStartSearch;
            xVacStart = -1;
            xVacEnd = xVacEndSearch;
            clock = 0.0f;
            if (!use.skipF1)
            {
                rise(tVacStartSearch, use.F1TEMP, use.F1RATE);
                hold(use.F1TEMP, use.F1TIME);
            }
            if (!use.skipF2)
            {
                rise(tVacStartSearch, use.F2TEMP, use.F2RATE);
                hold(use.F2TEMP, use.F2TIME);
            }
            rise((int)tCur, use.F3TEMP, use.F3RATE);
            hold(use.F3TEMP, use.F3TIME);
        }

    }

}


