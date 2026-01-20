
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SemesterTest2
{
    class CBook : CItem
    {
        //Data Fields
        private int iPages;
        private string sRegion;

        //Properties
        public int Pages
        {
            get { return iPages; }
            set
            {
                if (value < 0)
                {
                    MessageBox.Show("Invalid Pages!");
                }
                iPages = value;
                
            }
        }
        public string Region
        {
            get { return sRegion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    MessageBox.Show("Region cannot be empty.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                sRegion = value;
            }
        }
        public ItemType ItemType { get; set; }

        //Method
        public override string Describe()
        {
            return string.Format("{0} by {1} Year: {2} — Book, {3} Pages", base.Title, base.Author, base.Year, Pages);
        }


        //Constructor
        public CBook(string _sTitle, string _sAuthor, int _iYear, int _iPages, ItemType _itemType)
        : base(_sTitle, _sAuthor, _iYear)
        {
            Pages = _iPages;
            ItemType = _itemType;
            Count++;
        }
    }
}
