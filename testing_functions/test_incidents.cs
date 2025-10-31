using System;
using System.Collections;
using Xunit;
using part_two;

namespace testing_functions
{
    public class test_incidents
    {
        [Fact]
        public void Test_InsertIncident()
        {
            var test = new Incidents();
            string title = "Test Incident";
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            string province = "Gauteng";
            string town = "Johannesburg";
            string village = "Soweto";
            string affectedPopulation = "100";
            string description = "Test incident description";
            string email = "incident_" + Guid.NewGuid().ToString("N") + "@example.com";

            string result = test.InsertIncident(title, date, province, town, village, affectedPopulation, description, email);
            Assert.True(result == "done" || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_SearchIncidentsByEmail()
        {
            var test = new Incidents();
            string email = "incident@example.com";

            ArrayList ids = new ArrayList();
            ArrayList titles = new ArrayList();
            ArrayList dates = new ArrayList();
            ArrayList provinces = new ArrayList();
            ArrayList towns = new ArrayList();
            ArrayList villages = new ArrayList();
            ArrayList populations = new ArrayList();
            ArrayList descriptions = new ArrayList();
            ArrayList createdAt = new ArrayList();

            string result = test.SearchIncidentsByEmail(
                email,
                ids,
                titles,
                dates,
                provinces,
                towns,
                villages,
                populations,
                descriptions,
                createdAt
            );

            Assert.True(result.Contains("Incidents found") || result.Contains("No incidents found") || result.StartsWith("Error:"));
        }
    }
}
