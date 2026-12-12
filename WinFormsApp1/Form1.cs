using System.Reflection.Emit;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Shifrovanie shifrovanie = new Shifrovanie();


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button_Click(object sender, EventArgs e)
        {



            string key = textBox1.Text;

            shifrovanie.Generation_keys_16(key, label1, label5);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = Convert.ToInt32(textBox2.Text);
            if (num >= 1 && num <= 16)
            {
                label4.Text += "Ключ " + num + ": " + shifrovanie.keys_16[num - 1] + "\n";
            }
            else
            {
                MessageBox.Show("не то число");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string word = textBox3.Text;
            label8.Text = shifrovanie.Prodolshenie(word, shifrovanie.keys_16, label10);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string shifr_word = label8.Text;

            
            label11.Text += shifrovanie.Rasshifrovanie(shifr_word, shifrovanie.keys_16);
        }
    }
    public class Shifrovanie
    {
        public List<string> keys_16 = new List<string>();
        public void Generation_keys_16(string key, System.Windows.Forms.Label label1, System.Windows.Forms.Label label5)
        {

            if (key.Length != 8 || !key.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')))
            {
                MessageBox.Show("Формат ввода 8 латинских букв или цифр");
                return;
            }
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            
            byte[] list_key_16_system = System.Text.Encoding.GetEncoding(1251).GetBytes(key);





            string bits64 = "";
            foreach (byte b in list_key_16_system)
            {
                bits64 += Convert.ToString(b, 2).PadLeft(8, '0');
            }


            string bits56 = "";

            int[] PC1 = {

                57, 49, 41, 33, 25, 17,  9,
                1, 58, 50, 42, 34, 26, 18,
                10,  2, 59, 51, 43, 35, 27,
                19, 11,  3, 60, 52, 44, 36,
                63, 55, 47, 39, 31, 23, 15,
                7, 62, 54, 46, 38, 30, 22,
                14,  6, 61, 53, 45, 37, 29,
                21, 13,  5, 28, 20, 12,  4
            };

            for (int i = 0; i < PC1.Length; i++)
            {
                bits56 += Convert.ToString(bits64[PC1[i] - 1]);
            }


            string C = "";
            string D = "";


            for (int i = 0; i < bits56.Length; i++)
            {
                if (i < 28)
                {

                    C += bits56[i];
                }
                else
                {
                    D += bits56[i];
                }
            }


            


            int[] PC2 = {
                14, 17, 11, 24,  1,  5,
                3, 28, 15,  6, 21, 10,
                23, 19, 12,  4, 26,  8,
                16,  7, 27, 20, 13,  2,
                41, 52, 31, 37, 47, 55,
                30, 40, 51, 45, 33, 48,
                44, 49, 39, 56, 34, 53,
                46, 42, 50, 36, 29, 32
            };


            int round = 0;

            while(true)
            {
                round++;
                

                if (round == 1 || round == 2 || round == 9 || round == 16)
                {
                    C = C.Substring(1) + C[0];
                    D = D.Substring(1) + D[0];
                }


                if ((round >= 3 && round <= 8) || (round >= 10 && round <= 15))
                {
                    C = C.Substring(2) + C[0] + C[1];
                    D = D.Substring(2) + D[0] + D[1];
                }
                label5.Text += "C" + round + ": " + C + "\n";



                string CD = C + D;  


                string key48 = "";
                for (int i = 0; i < PC2.Length; i++)
                {
                    key48 += CD[PC2[i] - 1];
                }

                
                keys_16.Add(key48);

                if (round == 16)
                {
                    break;
                }



            }

            int count = 0;
            foreach(string k in keys_16)
            {
                if (count == 0)
                {
                    label1.Text += "Ключ 1: " + k + '\n';
                }

                else if(count == 15)
                {
                    label1.Text += "Ключ 16: " + k + '\n';
                }
                count++;
                
            }

            
        }


        public string Prodolshenie(string word, List<string> keys_16, System.Windows.Forms.Label label10)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);


            byte[] word_new = System.Text.Encoding.GetEncoding(1251).GetBytes(word);

            string word_bits = "";
            foreach (byte b in word_new)
            {
                word_bits += Convert.ToString(b, 2).PadLeft(8, '0');
            }

            int[] IP = {
                58, 50, 42, 34, 26, 18, 10, 2,
                60, 52, 44, 36, 28, 20, 12, 4,
                62, 54, 46, 38, 30, 22, 14, 6,
                64, 56, 48, 40, 32, 24, 16, 8,
                57, 49, 41, 33, 25, 17,  9, 1,
                59, 51, 43, 35, 27, 19, 11, 3,
                61, 53, 45, 37, 29, 21, 13, 5,
                63, 55, 47, 39, 31, 23, 15, 7
            };

            string perestavlenie_bits = "";

            for(int i = 0;  i < IP.Length; i++)
            {
                perestavlenie_bits += Convert.ToString(word_bits[IP[i] - 1]);
            }


            string L = "";
            string R = "";


            for (int i = 0; i < perestavlenie_bits.Length; i++)
            {
                if (i < 32)
                {

                    L += perestavlenie_bits[i];
                }
                else
                {
                    R += perestavlenie_bits[i];
                }
            }




            int[] S1 = {
                14,  4, 13,  1,  2, 15, 11,  8,  3, 10,  6, 12,  5,  9,  0,  7,
                 0, 15,  7,  4, 14,  2, 13,  1, 10,  6, 12, 11,  9,  5,  3,  8,
                 4,  1, 14,  8, 13,  6,  2, 11, 15, 12,  9,  7,  3, 10,  5,  0,
                15, 12,  8,  2,  4,  9,  1,  7,  5, 11,  3, 14, 10,  0,  6, 13
            };

            int[] S2 = {
                15,  1,  8, 14,  6, 11,  3,  4,  9,  7,  2, 13, 12,  0,  5, 10,
                 3, 13,  4,  7, 15,  2,  8, 14, 12,  0,  1, 10,  6,  9, 11,  5,
                 0, 14,  7, 11, 10,  4, 13,  1,  5,  8, 12,  6,  9,  3,  2, 15,
                13,  8, 10,  1,  3, 15,  4,  2, 11,  6,  7, 12,  0,  5, 14,  9
            };

            int[] S3 = {
                10,  0,  9, 14,  6,  3, 15,  5,  1, 13, 12,  7, 11,  4,  2,  8,
                13,  7,  0,  9,  3,  4,  6, 10,  2,  8,  5, 14, 12, 11, 15,  1,
                13,  6,  4,  9,  8, 15,  3,  0, 11,  1,  2, 12,  5, 10, 14,  7,
                 1, 10, 13,  0,  6,  9,  8,  7,  4, 15, 14,  3, 11,  5,  2, 12
            };

            int[] S4 = {
                 7, 13, 14,  3,  0,  6,  9, 10,  1,  2,  8,  5, 11, 12,  4, 15,
                13,  8, 11,  5,  6, 15,  0,  3,  4,  7,  2, 12,  1, 10, 14,  9,
                10,  6,  9,  0, 12, 11,  7, 13, 15,  1,  3, 14,  5,  2,  8,  4,
                 3, 15,  0,  6, 10,  1, 13,  8,  9,  4,  5, 11, 12,  7,  2, 14
            };

            int[] S5 = {
                 2, 12,  4,  1,  7, 10, 11,  6,  8,  5,  3, 15, 13,  0, 14,  9,
                14, 11,  2, 12,  4,  7, 13,  1,  5,  0, 15, 10,  3,  9,  8,  6,
                 4,  2,  1, 11, 10, 13,  7,  8, 15,  9, 12,  5,  6,  3,  0, 14,
                11,  8, 12,  7,  1, 14,  2, 13,  6, 15,  0,  9, 10,  4,  5,  3
            };

            int[] S6 = {
                12,  1, 10, 15,  9,  2,  6,  8,  0, 13,  3,  4, 14,  7,  5, 11,
                10, 15,  4,  2,  7, 12,  9,  5,  6,  1, 13, 14,  0, 11,  3,  8,
                 9, 14, 15,  5,  2,  8, 12,  3,  7,  0,  4, 10,  1, 13, 11,  6,
                 4,  3,  2, 12,  9,  5, 15, 10, 11, 14,  1,  7,  6,  0,  8, 13
            };

            int[] S7 = {
                 4, 11,  2, 14, 15,  0,  8, 13,  3, 12,  9,  7,  5, 10,  6,  1,
                13,  0, 11,  7,  4,  9,  1, 10, 14,  3,  5, 12,  2, 15,  8,  6,
                 1,  4, 11, 13, 12,  3,  7, 14, 10, 15,  6,  8,  0,  5,  9,  2,
                 6, 11, 13,  8,  1,  4, 10,  7,  9,  5,  0, 15, 14,  2,  3, 12
            };

            int[] S8 = {
                13,  2,  8,  4,  6, 15, 11,  1, 10,  9,  3, 14,  5,  0, 12,  7,
                 1, 15, 13,  8, 10,  3,  7,  4, 12,  5,  6, 11,  0, 14,  9,  2,
                 7, 11,  4,  1,  9, 12, 14,  2,  0,  6, 10, 13, 15,  3,  5,  8,
                 2,  1, 14,  7,  4, 10,  8, 13, 15, 12,  9,  0,  3,  5,  6, 11
            };



            int[] P = {
                16,  7, 20, 21,
                29, 12, 28, 17,
                 1, 15, 23, 26,
                 5, 18, 31, 10,
                 2,  8, 24, 14,
                32, 27,  3,  9,
                19, 13, 30,  6,
                22, 11,  4, 25
            };

            int[] E = {
                    32,  1,  2,  3,  4,  5,
                     4,  5,  6,  7,  8,  9,
                     8,  9, 10, 11, 12, 13,
                    12, 13, 14, 15, 16, 17,
                    16, 17, 18, 19, 20, 21,
                    20, 21, 22, 23, 24, 25,
                    24, 25, 26, 27, 28, 29,
                    28, 29, 30, 31, 32,  1
            };



            int round = 0;

            while (true)
            {
                round++;

                string R_vrem = R;

                

                string rashirinie_bits = "";

                for (int i = 0; i < E.Length; i++)
                {
                    rashirinie_bits += R[E[i] - 1];

                }


                string xor = "";

                string key_tecush = keys_16[round - 1];


                for(int i = 0;i < rashirinie_bits.Length;i++)
                {
                    if ((rashirinie_bits[i] == '1') && (key_tecush[i] == '1') || (rashirinie_bits[i] == '0') && (key_tecush[i] == '0'))
                    {
                        xor += "0";
                    }
                    else
                    {
                        xor += "1";
                    }
                }

                string xor_s1 = "";

                string xor_s2 = "";

                string xor_s3 = "";

                string xor_s4 = "";

                string xor_s5 = "";

                string xor_s6 = "";

                string xor_s7 = "";

                string xor_s8 = "";

                label10.Text += "Номер раунда: " + round + "\nR(i-1): " + R_vrem + "\nE(R): " + rashirinie_bits + "\nxor:" + xor + "\n";

                for (int i = 0; i< xor.Length; i++)
                {
                    if (i < 6)
                    {
                        xor_s1 += xor[i];
                    }
                    if (i >= 6 && i < 12)
                    {
                        xor_s2 += xor[i];
                    }
                    if (i >= 12 && i < 18)
                    {
                        xor_s3 += xor[i];
                    }
                    if (i >= 18 && i < 24)
                    {
                        xor_s4 += xor[i];
                    }
                    if (i >= 24 && i < 30)
                    {
                        xor_s5 += xor[i];
                    }
                    if (i >= 30 && i < 36)
                    {
                        xor_s6 += xor[i];

                    }
                    if (i >= 36 && i < 42)
                    {
                        xor_s7 += xor[i];
                    }
                    if (i >= 42 && i < 48)
                    {
                        xor_s8 += xor[i];
                    }

                }

                string s_bits32 = "";

                s_bits32 += Preobrazovanie_S(xor_s1, S1);
                s_bits32 += Preobrazovanie_S(xor_s2, S2);
                s_bits32 += Preobrazovanie_S(xor_s3, S3);
                s_bits32 += Preobrazovanie_S(xor_s4, S4);
                s_bits32 += Preobrazovanie_S(xor_s5, S5);
                s_bits32 += Preobrazovanie_S(xor_s6, S6);
                s_bits32 += Preobrazovanie_S(xor_s7, S7);
                s_bits32 += Preobrazovanie_S(xor_s8, S8);



                string p_bits = "";

                for(int i = 0; i < P.Length; i++)
                {
                    p_bits += s_bits32[P[i] - 1];
                }


                string R_new = "";


                for (int i = 0;i < 32; i++)
                {
                    if (L[i] == p_bits[i])
                    {
                        R_new += "0";
                    }
                    else
                    {
                        R_new += "1";
                    }
                }


                R = R_new;

                
                L = R_vrem;

                

                if (round == 16)
                {
                    break;
                }



            }

            string LR_64bits = "";

            LR_64bits += R;
            LR_64bits += L;




            int[] IP_Inv = {
                40,  8, 48, 16, 56, 24, 64, 32,
                39,  7, 47, 15, 55, 23, 63, 31,
                38,  6, 46, 14, 54, 22, 62, 30,
                37,  5, 45, 13, 53, 21, 61, 29,
                36,  4, 44, 12, 52, 20, 60, 28,
                35,  3, 43, 11, 51, 19, 59, 27,
                34,  2, 42, 10, 50, 18, 58, 26,
                33,  1, 41,  9, 49, 17, 57, 25
            };


            string shifr_bits = "";

            for (int i = 0; i < IP_Inv.Length; i++)
            {
                shifr_bits += LR_64bits[IP_Inv[i] - 1];
            }


            string shifr_word = "";

            for (int i = 0; i < 16; i++)
            {

                shifr_word += Convert.ToInt32(shifr_bits.Substring(i * 4, 4), 2).ToString("X");


            }
            
            return shifr_word;

        }
        public string Preobrazovanie_S(string stroka_s, int[] S)
        {
            string skleika = "";
            
            skleika += stroka_s[0];
            skleika += stroka_s[5];
            

            int num = Convert.ToInt32(skleika, 2);

            int num_stolb = Convert.ToInt32(stroka_s.Substring(1, 4), 2);

            int num_s = S[(num * 16) + num_stolb];


            string num_s_4bit = Convert.ToString(num_s, 2).PadLeft(4, '0');

            return num_s_4bit;
        }

        public string Rasshifrovanie(string shifr, List<string> keys_16)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            string word_bits = "";
            for (int i = 0; i < shifr.Length; i++)
            {
                int num = Convert.ToInt32(shifr[i].ToString(), 16);
                word_bits += Convert.ToString(num, 2).PadLeft(4, '0');
            }

            List<string> rev_keys = new List<string>(keys_16);
            rev_keys.Reverse();

            int[] IP = {
                58, 50, 42, 34, 26, 18, 10, 2,
                60, 52, 44, 36, 28, 20, 12, 4,
                62, 54, 46, 38, 30, 22, 14, 6,
                64, 56, 48, 40, 32, 24, 16, 8,
                57, 49, 41, 33, 25, 17,  9, 1,
                59, 51, 43, 35, 27, 19, 11, 3,
                61, 53, 45, 37, 29, 21, 13, 5,
                63, 55, 47, 39, 31, 23, 15, 7
            };

            string perestavlenie_bits = "";
            for (int i = 0; i < IP.Length; i++)
            {
                perestavlenie_bits += Convert.ToString(word_bits[IP[i] - 1]);
            }

            string L = "";
            string R = "";
            for (int i = 0; i < perestavlenie_bits.Length; i++)
            {
                if (i < 32)
                {
                    L += perestavlenie_bits[i];
                }
                else
                {
                    R += perestavlenie_bits[i];
                }
            }

            int[] S1 = {
                14,  4, 13,  1,  2, 15, 11,  8,  3, 10,  6, 12,  5,  9,  0,  7,
                 0, 15,  7,  4, 14,  2, 13,  1, 10,  6, 12, 11,  9,  5,  3,  8,
                 4,  1, 14,  8, 13,  6,  2, 11, 15, 12,  9,  7,  3, 10,  5,  0,
                15, 12,  8,  2,  4,  9,  1,  7,  5, 11,  3, 14, 10,  0,  6, 13
            };

            int[] S2 = {
                15,  1,  8, 14,  6, 11,  3,  4,  9,  7,  2, 13, 12,  0,  5, 10,
                 3, 13,  4,  7, 15,  2,  8, 14, 12,  0,  1, 10,  6,  9, 11,  5,
                 0, 14,  7, 11, 10,  4, 13,  1,  5,  8, 12,  6,  9,  3,  2, 15,
                13,  8, 10,  1,  3, 15,  4,  2, 11,  6,  7, 12,  0,  5, 14,  9
            };

            int[] S3 = {
                10,  0,  9, 14,  6,  3, 15,  5,  1, 13, 12,  7, 11,  4,  2,  8,
                13,  7,  0,  9,  3,  4,  6, 10,  2,  8,  5, 14, 12, 11, 15,  1,
                13,  6,  4,  9,  8, 15,  3,  0, 11,  1,  2, 12,  5, 10, 14,  7,
                 1, 10, 13,  0,  6,  9,  8,  7,  4, 15, 14,  3, 11,  5,  2, 12
            };

            int[] S4 = {
                 7, 13, 14,  3,  0,  6,  9, 10,  1,  2,  8,  5, 11, 12,  4, 15,
                13,  8, 11,  5,  6, 15,  0,  3,  4,  7,  2, 12,  1, 10, 14,  9,
                10,  6,  9,  0, 12, 11,  7, 13, 15,  1,  3, 14,  5,  2,  8,  4,
                 3, 15,  0,  6, 10,  1, 13,  8,  9,  4,  5, 11, 12,  7,  2, 14
            };

            int[] S5 = {
                 2, 12,  4,  1,  7, 10, 11,  6,  8,  5,  3, 15, 13,  0, 14,  9,
                14, 11,  2, 12,  4,  7, 13,  1,  5,  0, 15, 10,  3,  9,  8,  6,
                 4,  2,  1, 11, 10, 13,  7,  8, 15,  9, 12,  5,  6,  3,  0, 14,
                11,  8, 12,  7,  1, 14,  2, 13,  6, 15,  0,  9, 10,  4,  5,  3
            };

            int[] S6 = {
                12,  1, 10, 15,  9,  2,  6,  8,  0, 13,  3,  4, 14,  7,  5, 11,
                10, 15,  4,  2,  7, 12,  9,  5,  6,  1, 13, 14,  0, 11,  3,  8,
                 9, 14, 15,  5,  2,  8, 12,  3,  7,  0,  4, 10,  1, 13, 11,  6,
                 4,  3,  2, 12,  9,  5, 15, 10, 11, 14,  1,  7,  6,  0,  8, 13
            };

            int[] S7 = {
                 4, 11,  2, 14, 15,  0,  8, 13,  3, 12,  9,  7,  5, 10,  6,  1,
                13,  0, 11,  7,  4,  9,  1, 10, 14,  3,  5, 12,  2, 15,  8,  6,
                 1,  4, 11, 13, 12,  3,  7, 14, 10, 15,  6,  8,  0,  5,  9,  2,
                 6, 11, 13,  8,  1,  4, 10,  7,  9,  5,  0, 15, 14,  2,  3, 12
            };

            int[] S8 = {
                13,  2,  8,  4,  6, 15, 11,  1, 10,  9,  3, 14,  5,  0, 12,  7,
                 1, 15, 13,  8, 10,  3,  7,  4, 12,  5,  6, 11,  0, 14,  9,  2,
                 7, 11,  4,  1,  9, 12, 14,  2,  0,  6, 10, 13, 15,  3,  5,  8,
                 2,  1, 14,  7,  4, 10,  8, 13, 15, 12,  9,  0,  3,  5,  6, 11
            };

            int[] P = {
                16,  7, 20, 21,
                29, 12, 28, 17,
                 1, 15, 23, 26,
                 5, 18, 31, 10,
                 2,  8, 24, 14,
                32, 27,  3,  9,
                19, 13, 30,  6,
                22, 11,  4, 25
            };

            int[] E = {
                32,  1,  2,  3,  4,  5,
                 4,  5,  6,  7,  8,  9,
                 8,  9, 10, 11, 12, 13,
                12, 13, 14, 15, 16, 17,
                16, 17, 18, 19, 20, 21,
                20, 21, 22, 23, 24, 25,
                24, 25, 26, 27, 28, 29,
                28, 29, 30, 31, 32,  1
            };

            int round = 0;

            while (true)
            {
                round++;
                string R_vrem = R;

                string rashirinie_bits = "";
                for (int i = 0; i < E.Length; i++)
                {
                    rashirinie_bits += R[E[i] - 1];
                }

                string xor = "";
                string key_tecush = rev_keys[round - 1];

                for (int i = 0; i < rashirinie_bits.Length; i++)
                {
                    if ((rashirinie_bits[i] == '1') && (key_tecush[i] == '1') || (rashirinie_bits[i] == '0') && (key_tecush[i] == '0'))
                    {
                        xor += "0";
                    }
                    else
                    {
                        xor += "1";
                    }
                }

                string xor_s1 = "";
                string xor_s2 = "";
                string xor_s3 = "";
                string xor_s4 = "";
                string xor_s5 = "";
                string xor_s6 = "";
                string xor_s7 = "";
                string xor_s8 = "";

                for (int i = 0; i < xor.Length; i++)
                {
                    if (i < 6)
                    {
                        xor_s1 += xor[i];
                    }
                    if (i >= 6 && i < 12)
                    {
                        xor_s2 += xor[i];
                    }
                    if (i >= 12 && i < 18)
                    {
                        xor_s3 += xor[i];
                    }
                    if (i >= 18 && i < 24)
                    {
                        xor_s4 += xor[i];
                    }
                    if (i >= 24 && i < 30)
                    {
                        xor_s5 += xor[i];
                    }
                    if (i >= 30 && i < 36)
                    {
                        xor_s6 += xor[i];
                    }
                    if (i >= 36 && i < 42)
                    {
                        xor_s7 += xor[i];
                    }
                    if (i >= 42 && i < 48)
                    {
                        xor_s8 += xor[i];
                    }
                }

                string s_bits32 = "";

                s_bits32 += Preobrazovanie_S(xor_s1, S1);
                s_bits32 += Preobrazovanie_S(xor_s2, S2);
                s_bits32 += Preobrazovanie_S(xor_s3, S3);
                s_bits32 += Preobrazovanie_S(xor_s4, S4);
                s_bits32 += Preobrazovanie_S(xor_s5, S5);
                s_bits32 += Preobrazovanie_S(xor_s6, S6);
                s_bits32 += Preobrazovanie_S(xor_s7, S7);
                s_bits32 += Preobrazovanie_S(xor_s8, S8);

                string p_bits = "";
                for (int i = 0; i < P.Length; i++)
                {
                    p_bits += s_bits32[P[i] - 1];
                }

                string R_new = "";
                for (int i = 0; i < 32; i++)
                {
                    if (L[i] == p_bits[i])
                    {
                        R_new += "0";
                    }
                    else
                    {
                        R_new += "1";
                    }
                }

                R = R_new;
                L = R_vrem;

                if (round == 16)
                {
                    break;
                }
            }

            string LR_64bits = "";

            LR_64bits += R;
            LR_64bits += L;

            int[] IP_Inv = {
                40,  8, 48, 16, 56, 24, 64, 32,
                39,  7, 47, 15, 55, 23, 63, 31,
                38,  6, 46, 14, 54, 22, 62, 30,
                37,  5, 45, 13, 53, 21, 61, 29,
                36,  4, 44, 12, 52, 20, 60, 28,
                35,  3, 43, 11, 51, 19, 59, 27,
                34,  2, 42, 10, 50, 18, 58, 26,
                33,  1, 41,  9, 49, 17, 57, 25
            };

            string rasshifr_bits = "";
            for (int i = 0; i < IP_Inv.Length; i++)
            {
                rasshifr_bits += LR_64bits[IP_Inv[i] - 1];
            }

            byte[] result_bytes = new byte[8];
            for (int i = 0; i < 8; i++)
            {
                result_bytes[i] = Convert.ToByte(rasshifr_bits.Substring(i * 8, 8), 2);
            }

            return System.Text.Encoding.GetEncoding(1251).GetString(result_bytes);
        }



    }
}
