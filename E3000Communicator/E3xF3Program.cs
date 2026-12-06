using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace E3000Communicator
{
      [Serializable]
    public class E3xF3Program
    {
        public List<string> errors = new List<string>();
        public string textLine = "";
        public char[] name = new char[24] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        public int ETEMP = 450; // entry point temperature A
        public int DR1TIME = 30; // dry close table time B
        public int DR2RATE = 60; // fire2 temp rate C
        public int DR2TEMP = 500; // fire2 hold temperature D
        public int DR2TIME = 60; // fire2 hold time  E
        public int F1RATE = 60; // fire1 temp rate F
        public int F1TEMP = 550;// fire1 hold temperature G
        public int F1TIME = 60; // fire1 hold time  H
        public int F2RATE = 60; // fire2 temp rate I
        public int F2TEMP = 700; // fire2 hold temperature J
        public int F2TIME = 60; // fire2 hold time  K
        public int F3RATE = 60; // fire3 temp rate L
        public int F3TEMP = 955; // fire3 hold temperature M
        public int F3TIME = 60; // fire3 hold time  N
        public int PTIME = 120; //  press time  O
        public int C1TIME = 120; // cool1 time P
        public int C1TEMP = 800; // cool1 temp Q
        public int C2TIME = 30; // open table time R
        public int VRTEMP = 1200; // vacuum run temperature S
        public int VSTIME = 60; // vacuum stop delay time T
        public int VSTEMP = 800; // vacuum stop temperature U
        public int PREDRYTIME = 30; // predry time V
        public int IDLETEMP = 300; // idle temp W
        public int cur_prog = 0;

        public bool ETEMP_err = false;
        public bool DR1TIME_err = false;
        public bool DR2RATE_err = false;
        public bool DR2TEMP_err = false;
        public bool DR2TIME_err = false;
        public bool F1RATE_err = false;
        public bool F1TEMP_err = false;
        public bool F1TIME_err = false;
        public bool F2RATE_err = false;
        public bool F2TEMP_err = false;
        public bool F2TIME_err = false;
        public bool F3RATE_err = false;
        public bool F3TEMP_err = false;
        public bool F3TIME_err = false;
        public bool PTIME_err = false;
        public bool C1TIME_err = false;
        public bool C1TEMP_err = false;
        public bool C2TIME_err = false;
        public bool VRTEMP_err = false;
        public bool VSTIME_err = false;
        public bool VSTEMP_err = false;
        public bool PREDRYTIME_err = false;
        public bool IDLETEMP_err = false;
        public bool cur_prog_err = false;
        public bool name_err = false;


        public bool skipF1 = false;
        public bool skipPress = false;
        public bool skipCool = false;
        public bool skipF2 = false;
        public bool skipDR2 = false;
        public int check()
        {
            this.ETEMP_err = false;
            this.DR1TIME_err = false;
            this.DR2RATE_err = false;
            this.DR2TEMP_err = false;
            this.DR2TIME_err = false;
            this.F1RATE_err = false;
            this.F1TEMP_err = false;
            this.F1TIME_err = false;
            this.F2RATE_err = false;
            this.F2TEMP_err = false;
            this.F2TIME_err = false;
            this.F3RATE_err = false;
            this.F3TEMP_err = false;
            this.F3TIME_err = false;
            this.PTIME_err = false;
            this.C1TIME_err = false;
            this.C1TEMP_err = false;
            this.C2TIME_err = false;
            this.VRTEMP_err = false;
            this.VSTIME_err = false;
            this.VSTEMP_err = false;
            this.PREDRYTIME_err = false;
            this.IDLETEMP_err = false;
            this.cur_prog_err = false;
            this.errors.Clear();
            return this.errors.Count;
        }
        public E3xF3Program()
        {

        }

        public E3xF3Program(string line)
            : this()
        {
            this.textLine = line;
            this.ETEMP = dig4(line, 30); // entry point temperature A
            this.DR1TIME = dig4(line, 35); // dry close table time B
            this.DR2RATE = dig3(line, 40); // fire2 temp rate C
            this.DR2TEMP = dig4(line, 44); // fire2 hold temperature D
            this.DR2TIME = dig4(line, 49); // fire2 hold time  E
            this.F1RATE = dig3(line, 54); // fire1 temp rate F
            this.F1TEMP = dig4(line, 58); // fire1 hold temperature G
            this.F1TIME = dig4(line, 63); // fire1 hold time  H
            this.F2RATE = dig3(line, 68); // fire2 temp rate I
            this.F2TEMP = dig4(line, 72); // fire2 hold temperature J
            this.F2TIME = dig4(line, 77); // fire2 hold time  K
            this.F3RATE = dig3(line, 82); // fire3 temp rate L
            this.F3TEMP = dig4(line, 86); // fire3 hold temperature M
            this.F3TIME = dig4(line, 91); // fire3 hold time  N
            this.PTIME = dig4(line, 96); //  press time  O
            this.C1TIME = dig4(line, 101); // cool1 time P
            this.C1TEMP = dig4(line, 106); // cool1 temp Q
            this.C2TIME = dig4(line, 111); // open table time R
            this.VRTEMP = dig4(line, 116); // vacuum run temperature S
            this.VSTIME = dig4(line, 121); // vacuum stop delay time T
            this.VSTEMP = dig4(line, 126); // vacuum stop temperature U
            this.PREDRYTIME = dig4(line, 131); // predry time V
            this.IDLETEMP = dig4(line, 136); // idle temp W
            this.cur_prog = dig3(line, 1);
            string namex = line.Substring(5, 24);
            for (int i = 0; i < 24; i++)
            {
                this.name[i] = namex[i];
            }
            int skip = dig3(line, 141);
            this.skipF1 = false;
            this.skipPress = false;
            this.skipCool = false;
            this.skipF2 = false;
            this.skipDR2 = false;
            // char pp = (char)skip;
            if ((skip & 0x10) != 0)
            {
                skipDR2 = true;
            }
            if ((skip & 0x08) != 0)
            {
                skipF2 = true;
            }
            if ((skip & 0x04) != 0)
            {
                skipCool = true;
            }
            if ((skip & 0x02) != 0)
            {
                skipPress = true;
            }
            if ((skip & 0x01) != 0)
            {
                skipF1 = true;
            }
        }
        public override String ToString()
        {
            String num = String.Format("  {0:D3}  ", this.cur_prog) + this.nameToString(); ;
            if (this.errors.Count == 0)
            {
                num = "  " + num;
            }
            else
            {
                num = "!!" + num ;
            }
            return num;


        }
        public int checkProgram()
        {
            this.ETEMP_err = false;
            this.DR1TIME_err = false;
            this.DR2RATE_err = false;
            this.DR2TEMP_err = false;
            this.DR2TIME_err = false;
            this.F1RATE_err = false;
            this.F1TEMP_err = false;
            this.F1TIME_err = false;
            this.F2RATE_err = false;
            this.F2TEMP_err = false;
            this.F2TIME_err = false;
            this.F3RATE_err = false;
            this.F3TEMP_err = false;
            this.F3TIME_err = false;
            this.PTIME_err = false;
            this.C1TIME_err = false;
            this.C1TEMP_err = false;
            this.C2TIME_err = false;
            this.VRTEMP_err = false;
            this.VSTIME_err = false;
            this.VSTEMP_err = false;
            this.PREDRYTIME_err = false;
            this.IDLETEMP_err = false;
            this.cur_prog_err = false;
            this.name_err = false;
            this.errors.Clear();
            if (this.cur_prog > 250)
            {
                this.errors.Add("CURPROG > 250");
                this.cur_prog_err = true;
            }
            if (this.DR2RATE < 30 || this.DR2RATE > 200)
            {
                this.errors.Add("30<DR2RATE<200");
                this.DR2RATE_err = true;
            }
            if (this.F1RATE < 30 || this.F1RATE > 200)
            {
                this.errors.Add("30<F1RATE<200");
                this.F1RATE_err = true;
            }
            if (this.F2RATE < 30 || this.F2RATE > 200)
            {
                this.errors.Add("30<F2RATE<200");
                this.F2RATE_err = true;
            }
            if (this.F3RATE < 30 || this.F3RATE > 200)
            {
                this.errors.Add("30<F3RATE<200");
                this.F3RATE_err = true;
            }
            if (this.PREDRYTIME < 0 || this.PREDRYTIME > 3599)
            {
                this.errors.Add("PREDRYTIME < 0 || PREDRYTIME > 3599");
                this.PREDRYTIME_err = true;
            }
            if (this.DR1TIME < 5 || this.DR1TIME > 3599)
            {
                this.errors.Add("DR1TIME < 5 || DR1TIME > 3599");
                this.DR1TIME_err = true;
            }
            if (this.DR2TIME < 0 || this.DR2TIME > 3599)
            {
                this.errors.Add("DR2TIME < 0 || DR2TIME > 3599");
                this.DR2TIME_err = true;
            }
            if (this.F1TIME < 0 || this.F1TIME > 3599)
            {
                this.errors.Add("F1TIME < 0 || F1TIME > 3599");
                this.F1TIME_err = true;
            }
            if (this.F2TIME < 0 || this.F2TIME > 3599)
            {
                this.errors.Add("F2TIME < 0 || F2TIME > 3599");
                this.F2TIME_err = true;
            }
            if (this.F3TIME < 0 || this.F3TIME > 3599)
            {
                this.errors.Add("F3TIME < 0 || F3TIME > 3599");
                this.F3TIME_err = true;
            }
            if (this.PTIME < 120 || this.PTIME > 3599)
            {
                this.errors.Add("PRESSTIME < 120 || PRESSTIME > 3599");
                this.PTIME_err = true;
            }
            if (this.C1TIME < 0 || this.C1TIME > 3599)
            {
                this.errors.Add("COOL1TIME < 0 || COOL1TIME > 3599");
                this.C1TIME_err = true;
            }
            if (this.C2TIME < 5 || this.C2TIME > 3599)
            {
                this.errors.Add("COOL2TIME < 5 || COOL2TIME > 3599");
                this.C2TIME_err = true;
            }
            if (this.VSTIME < 0 || this.VSTIME > 3599)
            {
                this.errors.Add("VACSTOPTIME < 0 || VACSTOPTIME > 3599");
                this.VSTIME_err = true;
            }
            //  if (skip > 7) valueError(line, "skip Value > 7", line.Substring(129));
            if (this.IDLETEMP < 150 || this.IDLETEMP > 700)
            {
                this.errors.Add("IDLETEMP < 150 || IDLETEMP > 700");
                this.IDLETEMP_err = true;
            }
            if (this.IDLETEMP > ETEMP - 20)
            {
                this.errors.Add("IDLETEMP > ETEMP-20");
                this.IDLETEMP_err = true;
            }
            if (this.ETEMP > 750)
            {
                this.errors.Add("ETEMP > 750");
                this.ETEMP_err = true;
            }
            if (this.ETEMP < this.IDLETEMP + 20 || this.ETEMP > this.DR2TEMP - 20)
            {
                this.errors.Add("ETEMP < IDLETEMP + 20||ETEMP > DR2TEMP - 20");
                this.ETEMP_err = true;
            }
            if (this.DR2TEMP < this.ETEMP + 20 || this.DR2TEMP > this.F1TEMP - 20)
            {
                this.errors.Add("DR2TEMP < ETEMP + 20 || DR2TEMP > F1TEMP - 20");
                this.DR2TEMP_err = true;
            }
            if (this.F1TEMP < this.DR2TEMP + 20 || this.F1TEMP > this.F2TEMP - 20)
            {
                this.errors.Add("F1TEMP < DR2TEMP + 20 || F1TEMP > F2TEMP - 20");
                this.F1TEMP_err = true;
            }
            if (this.F2TEMP < this.F1TEMP + 20 || this.F2TEMP > this.F3TEMP - 20)
            {
                this.errors.Add("F2TEMP < F1TEMP + 20 || F2TEMP > F3TEMP - 20");
                this.F2TEMP_err = true;
            }
            if (this.F3TEMP < this.F2TEMP + 20 || this.F3TEMP > 1150)
            {
                this.errors.Add("F3TEMP < F2TEMP + 20 || F3TEMP > 1150");
                this.F3TEMP_err = true;
            }
            if (this.C1TEMP < 300 || this.C1TEMP > 1150 || this.C1TEMP > this.F3TEMP)
            {
                this.errors.Add("C1TEMP < 300 || C1TEMP > 1150  || C1TEMP>F3TEMP");
                this.C1TEMP_err = true;
            }
            if (this.VRTEMP > 1250)
            {
                this.errors.Add("VRTEMP > 1250");
                this.VRTEMP_err = true;
            }
            if (this.VSTEMP > 1250)
            {
                this.errors.Add("VSTEMP > 1250");
                this.VSTEMP_err = true;
            }
            if (this.ETEMP < 325)
            {
                this.errors.Add("ETEMP<325");
                this.ETEMP_err = true;
            }
            string zz = "";
            for (int j = 0; j < 24; j++)
            {
                if (this.name[j] == 0x20) continue;
                if (this.name[j] < 0x30)
                {
                    zz = zz + string.Format("{0:D2}", j) + this.name[j] + "/ ";
                }

            }
            if (zz.Length != 0)
            {
                this.name_err = true;
                this.errors.Add(zz + " - bad chars");
            }
            return this.errors.Count;
        }
        // ************************************************************************

        int dig4(string line, int index) // convert 4 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 1000;
            i = i + (line[index + 1] - 0x30) * 100;
            i = i + (line[index + 2] - 0x30) * 10;
            i = i + (line[index + 3] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************

        int dig3(string line, int index) // convert 4 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 100;
            i = i + (line[index + 1] - 0x30) * 10;
            i = i + (line[index + 2] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************

        int dig2(string line, int index) // convert 2 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 10;
            i = i + (line[index + 1] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************
        void rs4(string q, int m)
        {
            this.textLine = this.textLine + q + String.Format("{0:D4}", m);
        }

        void rs3(string q, int m)
        {
            this.textLine = this.textLine + q + String.Format("{0:D3}", m);
        }
        // ************************************************************************
        public string getTextLine()
        {
            this.textLine = "";
            rs3("P", this.cur_prog);
            this.textLine = this.textLine + "N";
            this.textLine = this.textLine + nameToString();
            rs4("A", ETEMP);
            rs4("B", DR1TIME);
            rs3("C", DR2RATE);
            rs4("D", DR2TEMP);
            rs4("E", DR2TIME);

            rs3("F", F1RATE);
            rs4("G", F1TEMP);
            rs4("H", F1TIME);

            rs3("I", F2RATE);
            rs4("J", F2TEMP);
            rs4("K", F2TIME);

            rs3("L", F3RATE);
            rs4("M", F3TEMP);
            rs4("N", F3TIME);

            rs4("Y", PTIME);

            rs4("P", C1TIME);
            rs4("Q", C1TEMP);
            rs4("R", C2TIME);
            rs4("S", VRTEMP);
            rs4("T", VSTIME);
            rs4("U", VSTEMP);


            rs4("V", PREDRYTIME);
            rs4("W", IDLETEMP);

            int j = 0;
            if (skipF1 == true) j = j + 1;
            if (skipPress == true) j = j + 2;
            if (skipCool == true) j = j + 4;
            if (skipF2 == true) j = j + 8;
            if (skipDR2 == true) j = j + 16;
            rs3("X", j);
            this.textLine = this.textLine + "#";
            return this.textLine;
        }
        // ************************************************************************
        public  string nameToString()
        {
            string s = "";
            for (int i = 0; i < 24; i++)
            {
                s = s + this.name[i];
            }
            return s;
        }
        // ************************************************************************
        public static E3xF3Program clone(E3xF3Program inGames)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter bf = new BinaryFormatter();

                bf.Serialize(ms, inGames);
                ms.Position = 0;

                return (E3xF3Program)bf.Deserialize(ms);
            }



        }
        // ************************************************************************
    }
}
