using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rdSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rdMeduim.Checked)
            {
                lblSize.Text = "Meduim";
                return;
            }

            if (rdLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }
        void UpdateToppings()
        {
            UpdateTotalPrice();

            string ToppingsText = "";

            if (chkExtraCheese.Checked) ToppingsText = "Extra Chess";

            if (chkOnion.Checked) ToppingsText += ", Onion";

            if (chkMushrooms.Checked) ToppingsText += ", Mushrooms";

            if (chkOlives.Checked) ToppingsText += ", Olives";

            if (chkTomatos.Checked) ToppingsText += ", Tomatos";

            if (chkGreenPapper.Checked) ToppingsText += ", Green Peppers";

            if (ToppingsText.StartsWith(","))
            {
                ToppingsText = ToppingsText.Substring(1, ToppingsText.Length - 1).Trim();
            }
            if (ToppingsText == "") ToppingsText = "No Toppings";

            lblToppings.Text = ToppingsText;
        }
        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rdThin.Checked)
            {
                lblCrustType.Text = "Thin Crust";
                return;
            }
            if(rdThick.Checked) 
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }
        }
        void UpdateWhereToEat()
        {
            UpdateTotalPrice();
            if (rdEatIn.Checked) 
            {
                lblWhereToEat.Text = "Eat In";
                return;
            }
            if (rdTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out";
                return;
            }
        }
        float GetSelectedSizePrice()
        {
            if (rdSmall.Checked)
                return Convert.ToSingle(rdSmall.Tag);
            else if (rdMeduim.Checked)
                return Convert.ToSingle(rdMeduim.Tag);
            else
                return Convert.ToSingle(rdLarge.Tag);
        }
        float CalculateToppingsPrice()
        {

            float ToppingsPrice = 0;

            if (chkExtraCheese.Checked) 
                ToppingsPrice += Convert.ToSingle(chkExtraCheese.Tag);
            if (chkMushrooms.Checked)
                ToppingsPrice += Convert.ToSingle(chkMushrooms.Tag);
            if (chkOlives.Checked)
                ToppingsPrice += Convert.ToSingle(chkOlives.Tag);
            if (chkOnion.Checked)
                ToppingsPrice += Convert.ToSingle(chkOnion.Tag);
            if (chkTomatos.Checked)
                ToppingsPrice += Convert.ToSingle(chkTomatos.Tag);
            if (chkGreenPapper.Checked)
                ToppingsPrice += Convert.ToSingle(chkGreenPapper.Tag);

            return ToppingsPrice;
        }
        float GetSelectedCrustPrice() 
        {
            if (rdThin.Checked)
                return Convert.ToSingle(rdThin.Tag);
            else
                return Convert.ToSingle(rdThick.Tag);
        }    
        float CalculateTotalPrice() 
        {
            return GetSelectedSizePrice() + CalculateToppingsPrice() + GetSelectedCrustPrice();
        }
        void UpdateTotalPrice() 
        {
            lblPrice.Text = "$" + CalculateTotalPrice().ToString();
        }
        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }
        void ResetForm() 
        {
            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            btnOrderPizza.Enabled = true;

            rdMeduim.Checked = true;

            chkExtraCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkOnion.Checked = false;
            chkOlives.Checked = false;
            chkTomatos.Checked = false;
            chkGreenPapper.Checked = false;

            rdThin.Checked = true;

            rdEatIn.Checked = true;
        }

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdThin_CheckedChanged(object sender, EventArgs e)
        {
           UpdateCrust();
        }

        private void rdThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
           UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPapper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
           UpdateWhereToEat();
        }

        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK) 
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                    gbSize.Enabled = false;
                    gbCrust.Enabled = false;
                    gbToppings.Enabled = false;
                    gbWhereToEat.Enabled = false;
                    btnOrderPizza.Enabled = false;

            }
            else 
            {
                MessageBox.Show("Update your order", "Update",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
           ResetForm();
        }

      

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            float TotalPrice = CalculateTotalPrice();
            TotalPrice *= Convert.ToSingle(numericUpDown1.Value);
            lblPrice.Text = TotalPrice.ToString() + "$";
        }
    }
}
