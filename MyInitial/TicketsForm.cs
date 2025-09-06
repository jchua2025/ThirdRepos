using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Ticketing
{
    public partial class TicketsForm : Form
    {
        TicketPrice mTicketPrice;
        int mSection = 2;
        int mQuantity = 0;
        bool mDiscount = false;

        public TicketsForm()
        {
            InitializeComponent();
        }

        private void TicketsForm_Load(object sender, EventArgs e)
        {

        }

        private void cmdCalculate_Click(object sender, EventArgs e)
        {
            mQuantity = int.Parse(txtQuantity.Text);

            if (chkDiscount.Checked)
                { mDiscount = true; }
            else if (chkDiscount2.Checked)
            { mDiscount = true; }
            else { mDiscount = false; }

            if (radBalcony.Checked)
            { mSection = 1; }
            if (radGeneral.Checked)
            { mSection = 2; }
            if (radBox.Checked)
<<<<<<< HEAD
                { mSection = 3; }
            if (radStalls.Checked)
            {
                mSection = 4;
            }
=======
            { mSection = 3; }
>>>>>>> feat1.2_discount_type

            mTicketPrice = new TicketPrice(mSection, mQuantity, mDiscount);

            mTicketPrice.calculatePrice();
            lblAmount.Text = System.Convert.ToString(mTicketPrice.AmountDue);
        }

<<<<<<< HEAD
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{

		}
	}
=======
        private void chkDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDiscount.Checked)
            {
                chkDiscount2.Checked = false;
            }

        }
        private void chkDiscount2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDiscount2.Checked)
            {
                chkDiscount.Checked = false;
            }


        }
    }
>>>>>>> feat1.2_discount_type
}
