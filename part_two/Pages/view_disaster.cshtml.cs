using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;

namespace part_two.Pages
{
    public class view_disasterModel : PageModel
    {
        // Declare public instance-level ArrayLists for Incident
        public ArrayList IncidentIds = new ArrayList();
        public ArrayList IncidentTitles = new ArrayList();
        public ArrayList IncidentDates = new ArrayList();
        public ArrayList Provinces = new ArrayList();
        public ArrayList Towns = new ArrayList();
        public ArrayList Villages = new ArrayList();
        public ArrayList AffectedPopulations = new ArrayList();
        public ArrayList IncidentDescriptions = new ArrayList();
        public ArrayList CreatedAt = new ArrayList();

        // Instance of the Incidents class
        Incidents get_info = new Incidents();

        public void OnGet()
        {
            //  email to search for
            string emailToSearch = HttpContext.Session.GetString("user_email");

            // Call the SearchIncidentsByEmail method, passing the incident ArrayLists
            string resultMessage = get_info.SearchIncidentsByEmail(
                emailToSearch,
                IncidentIds,
                IncidentTitles,
                IncidentDates,
                Provinces,
                Towns,
                Villages,
                AffectedPopulations,
                IncidentDescriptions,
                CreatedAt
            );

           
        }




    }
}
