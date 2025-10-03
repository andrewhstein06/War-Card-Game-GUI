using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//Andrew Stein
//4/2/2024
//This program allows a user to play a game of slightly modified war with a computer

namespace WarCardGameGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int intNumberofPlayTimes; 
        int[] CARDS = new int[52];
        int intIndexDealCards;
        int intPlayer1Points;
        int intPlayer2Points;
        
        static int GetPlayer1(int currentindex, int[] CARDS)
        {
            int player1 = CARDS[currentindex];         
            return player1;
        }
        static int GetPlayer2(int currentindex, int[] CARDS)
        {
            int player2 = CARDS[currentindex+26];
            return player2;
        }

        static string DecodeValue(int comparevalue)
        {
            string strValue;
            switch (comparevalue)
            {
                case 1:
                    strValue = "Ace";
                    break;
                case 11:
                    strValue = "Jack";
                    break;
                case 12:
                    strValue = "Queen";
                    break;
                case 13:
                    strValue = "King";
                    break;
                default:
                    strValue = Convert.ToString(comparevalue);
                    break;
            }
            return strValue;
        }
        static string DecodeSuit(int currentplayer1card)
        {
            string strSuit;
            if (currentplayer1card > 39)
            {
                strSuit = "Hearts";
            }
            else if (currentplayer1card > 26)
            {
                strSuit = "Diamonds";
            }
            else if (currentplayer1card > 13)
            {
                strSuit = "Spades";
            }
            else
            {
                strSuit = "Clubs";
            }
            return strSuit;
        }

        private void btnDealCards_Click(object sender, EventArgs e)
        {
            lblPlayerScore.Text = "0";
            lblCompuerScore.Text = "0";
            intPlayer1Points = 0;
            intPlayer2Points = 0;

            intIndexDealCards = 0;
            Random rnd = new Random();
            
            Boolean bolinbounds = true;
            int intrandomnumber = rnd.Next(1, 53);
            while (intIndexDealCards < 52)
            {
                for (int i = 0; i <= intIndexDealCards; i++)
                {
                    if (CARDS[i] == intrandomnumber)
                    {
                        bolinbounds = false;
                    }
                }
                if (bolinbounds == false)
                {
                    intrandomnumber = rnd.Next(1, 53);
                    bolinbounds = true;
                }
                else
                {
                    bolinbounds = true;
                    CARDS[intIndexDealCards] = intrandomnumber;
                    intrandomnumber = rnd.Next(1, 53);
                    ++intIndexDealCards;
                }
            }
            btnDealCards.Visible = false;
            btnPlay.Visible = true;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {

            if (intNumberofPlayTimes < 26) 
            {
                
                //func select card
                int currentplayer1card = GetPlayer1(intNumberofPlayTimes, CARDS);
                int currentplayer2card = GetPlayer2(intNumberofPlayTimes, CARDS);
                //mod 13 to get compare value
                int comparevalue1 = currentplayer1card % 13 + 1;
                int comparevalue2 = currentplayer2card % 13 + 1;

                if (comparevalue1 > comparevalue2)
                {
                    intPlayer1Points += 2;
                    lblPlayerScore.Text = intPlayer1Points.ToString();
                }
                else if (comparevalue1 < comparevalue2)
                {
                    intPlayer2Points += 2;
                    lblCompuerScore.Text = intPlayer2Points.ToString();
                }
                else
                {
                    intPlayer1Points += 1;
                    intPlayer2Points += 1;
                    lblPlayerScore.Text = intPlayer1Points.ToString();
                    lblCompuerScore.Text = intPlayer2Points.ToString();
                }

                string strValue1 = DecodeValue(comparevalue1);
                string strValue2 = DecodeValue(comparevalue2);

                string strSuit1 = DecodeSuit(currentplayer1card);
                string strSuit2 = DecodeSuit(currentplayer2card);

                lblPlayerOutput.Text = ("Players Card: " + strValue1 +" of " + strSuit1);
                lblComputerOutput.Text = ("Computers Card: " + strValue2 + " of " + strSuit2);

                ++intNumberofPlayTimes;
            }

            else
            {
                intNumberofPlayTimes = 0;
                btnDealCards.Visible = true;
                btnPlay.Visible = false;
            }
        }
    }
}
