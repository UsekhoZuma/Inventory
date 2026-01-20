

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SemesterTest2
{
    public abstract class CItem
    {
        //Data Fields
        private string sTitle;
        private string sAuthor;
        private int iYear;

        //Properties
        public string Title
        {
            get { return sTitle; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    MessageBox.Show("Invalid Title!");
                }
                sTitle = value;
            }
        }

        public string Author
        {
            get { return sAuthor; }
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                     MessageBox.Show("Invalid Author!");
                }
                sAuthor = value;
            }
        }

        public int Year
        {
            get { return iYear; }
            set 
            {
                if (value < 1900 || value > 2025)
                {
                        MessageBox.Show("Invalid Year!");
                }
             
                iYear = value;
                
            }
        }

        //List
        public static List<CItem> AllItems;

        //Auto-Implemented Property
        public static int Count { get; set; }

        //Constructor
        public CItem(string _sTitle, string _sAuthor, int _iYear)
        {
            Title = _sTitle;
            Author = _sAuthor;
            Year = _iYear;
            Count++;
        }

        //Method
        public abstract string Describe();
    }

    
}
