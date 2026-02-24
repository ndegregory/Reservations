using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reservations
{
    public partial class Form1 : Form
    {
        // Define constant prices per night for weekdays and weekends
        private const decimal Price_Per_Night_Weekday = 120m;
        private const decimal Price_Per_Night_Weekend = 150m;
        // Define the maximum number of years a reservaton can be made in advance
        private const int Max_Reservation_Years = 5;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            DateTime currentDate = DateTime.Now.Date;
            DateTime defaultArrivalDate = currentDate;
            // Set the default departure date to 3 days after the current date
            DateTime defaultDepartureDate = currentDate.AddDays(3);

            // Display the default dates in the respective text boxes
            txtArrivalDate.Text = defaultArrivalDate.ToString("MM/dd/yyyy");
            txtDepartureDate.Text = defaultDepartureDate.ToString("MM/dd/yyyy");
        }
                
        private void btnCalculate_Click_1(object sender, EventArgs e)
        
        {
            // Only procced if all input data is valid
            if (IsValidData())
            {
                // Parse the arrival and depature dates from the text boxes
                DateTime arrivalDate = DateTime.Parse(txtArrivalDate.Text);
                DateTime departureDate = DateTime.Parse(txtDepartureDate.Text);

                // Ensure the departure date is after the arrival date
                if (departureDate <= arrivalDate)
                {
                    MessageBox.Show("Departure date must be after arrival date.", "Entry Error");
                    txtDepartureDate.Focus();
                    return;
                }

                // Calculate the duration of the stay in days
                TimeSpan duration = departureDate - arrivalDate;
                int numberOfNights = (int)duration.TotalDays;
                decimal totalPrice = 0;
                DateTime currentDate = arrivalDate;

                // Loop through each night of the reservation to calculate the total price
                while (currentDate < departureDate)
                {
                    // Apply weekend pricing for Friday and Saturday nights
                    if (currentDate.DayOfWeek == DayOfWeek.Friday || currentDate.DayOfWeek == DayOfWeek.Saturday)
                    {
                        totalPrice += Price_Per_Night_Weekend;
                    }
                    else // Apply weekday pricing for other days
                    {
                        totalPrice += Price_Per_Night_Weekday;
                    }
                    currentDate = currentDate.AddDays(1); // Move to the next day
                }

                // Calculate the average price per night, avoiding division by zero
                decimal averagePricePerNight = numberOfNights > 0 ? totalPrice / numberOfNights : 0;

                // Display the calculated results in the respective text boxes
                txtNights.Text = numberOfNights.ToString();
                txtTotalPrice.Text = totalPrice.ToString("c");
                txtAvgPrice.Text = averagePricePerNight.ToString("c");
            }
        }

        public bool IsValidData()
        {
            return
                IsPresent(txtArrivalDate, "Arrival Date") &&
                IsDateTime(txtArrivalDate, "Arrival Date") &&
                IsWithinRange(txtArrivalDate, "Arrival Date", DateTime.Now.Date, DateTime.Now.Date.AddYears(Max_Reservation_Years)) &&
                IsPresent(txtDepartureDate, "Departure Date") &&
                IsDateTime(txtDepartureDate, "Departure Date") &&
                IsWithinRange(txtDepartureDate, "Departure Date", DateTime.Now.Date, DateTime.Now.Date.AddYears(Max_Reservation_Years));
        }

        public bool IsPresent(TextBox textBox, string name)
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                MessageBox.Show($"{name} is a required field.", "Entry Error");
                textBox.Focus(); // Set focus to the empty text box
                return false;
            }
            return true;
        }

        public bool IsDateTime(TextBox textBox, string name)
        {
            if (!DateTime.TryParse(textBox.Text, out _))
            {
                MessageBox.Show($"{name} must be a valid date.", "Entry Error");
                textBox.Focus(); // Set focus to the invalid text box
                return false;
            }
            return true;
        }

        public bool IsWithinRange(TextBox textBox, string name, DateTime min, DateTime max)
        {
            if (DateTime.TryParse(textBox.Text, out DateTime date))
            {
                if (date < min || date > max)
                {
                    MessageBox.Show($"{name} must be between {min:MM/dd/yyyy} and {max:MM/dd/yyyy}.", "Entry Error");
                    textBox.Focus(); // Set focus to the out-of-range text box
                    return false;
                }
                return true;
            }
            return true; // Should ideally not be reached if IsDateTime is called first
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the current form
        }

        
    }
}   