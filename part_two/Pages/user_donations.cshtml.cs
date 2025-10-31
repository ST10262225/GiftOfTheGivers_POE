using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;

namespace part_two.Pages
{
    public class user_donationsModel : PageModel
    {

        // Class instance
        Donations get_donations = new Donations();

        // Declare public instance-level ArrayLists
        public ArrayList DonorNames = new ArrayList();
        public ArrayList DonorEmails = new ArrayList();
        public ArrayList PhoneNumbers = new ArrayList();
        public ArrayList DonationTypes = new ArrayList();
        public ArrayList DatesDonated = new ArrayList();
        public ArrayList TimesDonated = new ArrayList();
        public ArrayList Genders = new ArrayList();
        public ArrayList Roles = new ArrayList();
        public ArrayList DonationDetails = new ArrayList();
        public ArrayList SharedTo = new ArrayList();
        public string on_load = "";
        public void OnGet()
        {
            // Get the email of the user from session
            string email = HttpContext.Session.GetString("user_email");

            // Check if the email is not null or empty
            if (!string.IsNullOrEmpty(email))
            {
                // Call the SearchDonationsByEmail method and pass the ArrayLists
                string result = get_donations.SearchDonationsByEmail(
                    email,
                    DonorNames,
                    DonorEmails,
                    PhoneNumbers,
                    DonationTypes,
                    DatesDonated,
                    TimesDonated,
                    Genders,
                    Roles,
                    DonationDetails,
                    SharedTo
                );
                on_load = "";


            }
            else
            {
                on_load = "reload";
            }
        }

    }
}
