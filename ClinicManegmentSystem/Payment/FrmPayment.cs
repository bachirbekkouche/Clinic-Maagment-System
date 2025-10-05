using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicBusinessLayer;
using ClinicManegmentSystem.Appointment;

namespace ClinicManegmentSystem.Payment
{
    public partial class FrmPayment : Form
    {
        int Appoitment_ID;
        FrmAddNewAppointment.enMode _Mode;
        public FrmPayment(int Appoitment_ID,FrmAddNewAppointment.enMode Mode)
        {
            InitializeComponent();

            if(Appoitment_ID > 0)
            {
                this.Appoitment_ID = Appoitment_ID;
            }
            this._Mode = Mode;
        }

        private void _AddPayment()
        {
            clsPayment Payment = new clsPayment();
            Payment.AdditionalNotes = TxtNote.Text;
            Payment.PaymentMethod = cbMethod.Text;
            Payment.PaymentDate = dateTimePicker1.Value;
            Payment.AmountPaid = decimal.Parse(TxtAmountPaid.Text);

            if (Payment.Save())
            {
                if (MessageBox.Show("Payment Added Succsfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    TxtNote.ResetText();
                    TxtAmountPaid.ResetText();
                }

                clsAppointment.AddPaymentIDtoAppointmentTable(Appoitment_ID, Payment.PaymentID);
            }
            else
            {
                if (MessageBox.Show("Payment Don't Addes Succsfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {

                }

            }
        }

        private void _UpdatePayment()
        {
            clsPayment Payment = clsPayment.Find(clsAppointment.Find(Appoitment_ID).PaymentID);
            Payment.AdditionalNotes = TxtNote.Text;
            Payment.PaymentMethod = cbMethod.Text;
            Payment.PaymentDate = dateTimePicker1.Value;
            Payment.AmountPaid = decimal.Parse(TxtAmountPaid.Text);

            if (Payment.Save())
            {
                if (MessageBox.Show("Payment Updated Succsfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    TxtNote.ResetText();
                    TxtAmountPaid.ResetText();
                }

             }
            else
            {
                if (MessageBox.Show("Payment Don't Updated Succsfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {

                }

            }
        }

            private void FrmPayment_Load(object sender, EventArgs e)
        {
            cbMethod.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode== FrmAddNewAppointment.enMode.enAddMode)
            {
                _AddPayment();
            }
            else
            {
                _UpdatePayment();
            }

        }

        private void TxtAmountPaid_OnValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TxtAmountPaid.Text) || TxtAmountPaid.Text != ".")
            {
            if (!int.TryParse(TxtAmountPaid.Text,out int a))
            {
                MessageBox.Show("Please Entre Only a Number", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtAmountPaid.ResetText();
            }
            }
        }
    }
}
