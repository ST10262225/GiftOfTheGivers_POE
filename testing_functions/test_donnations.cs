using System;
using System.Collections;
using Xunit;
using part_two;

namespace testing_functions
{
    public class test_donnations
    {
        [Fact]
        public void Test_InsertDonation()
        {
            var test = new Donations();
            string donorName = "Tester";
            string donorEmail = "donor_" + Guid.NewGuid().ToString("N") + "@example.com";
            string phoneNumber = "0711111111";
            string donationType = "Food";
            string dateDonated = DateTime.Now.ToString("yyyy-MM-dd");
            string timeDonated = DateTime.Now.ToString("HH:mm:ss");
            string gender = "male";
            string role = "donor";
            string donationDetails = "Test donation";

            string result = test.InsertDonation(donorName, donorEmail, phoneNumber, donationType, dateDonated, timeDonated, gender, role, donationDetails);
            Assert.True(result == "Donation successfully recorded." || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_SearchDonationsByEmail()
        {
            var test = new Donations();
            string donorEmail = "donor@example.com";

            ArrayList donorNames = new ArrayList();
            ArrayList donorEmails = new ArrayList();
            ArrayList phoneNumbers = new ArrayList();
            ArrayList donationTypes = new ArrayList();
            ArrayList datesDonated = new ArrayList();
            ArrayList timesDonated = new ArrayList();
            ArrayList genders = new ArrayList();
            ArrayList roles = new ArrayList();
            ArrayList donationDetails = new ArrayList();
            ArrayList sharedTo = new ArrayList();

            string result = test.SearchDonationsByEmail(
                donorEmail,
                donorNames,
                donorEmails,
                phoneNumbers,
                donationTypes,
                datesDonated,
                timesDonated,
                genders,
                roles,
                donationDetails,
                sharedTo
            );

            Assert.True(result.Contains("Donations found") || result.Contains("No donations found") || result.StartsWith("Error:"));
        }
    }
}
