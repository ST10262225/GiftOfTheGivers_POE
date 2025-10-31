using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualBasic;
using System.Collections;

namespace part_two.Pages
{
    public class task_inModel : PageModel
    {

        task_asigns assign = new task_asigns();

        public ArrayList taskIds = new ArrayList();
        public ArrayList taskNames = new ArrayList();
        public ArrayList taskDescriptions = new ArrayList();
        public ArrayList dueDates = new ArrayList();
        public ArrayList incidentIds = new ArrayList();
        public ArrayList incidentTitles = new ArrayList();
        public ArrayList incidentDates = new ArrayList();
        public ArrayList provinces = new ArrayList();
        public ArrayList towns = new ArrayList(); 
        public ArrayList villages = new ArrayList(); 
        public ArrayList affectedPopulations = new ArrayList();
        public ArrayList incidentDescriptions = new ArrayList(); 
        public ArrayList emails = new ArrayList(); 
        public ArrayList createdAts = new ArrayList(); 
        public ArrayList assignedUserIds = new ArrayList();
        public ArrayList assignedUserNames = new ArrayList();

        public void OnGet()
        {
            // Get the user ID from the session using their email
            string email = HttpContext.Session.GetString("user_email");
            if (email != ""&&email!=null)
            {


                int id = assign.get_id(email);

                // Call the GetVolunteerTasks method with all the necessary ArrayLists
                assign.GetVolunteerTasks(id, taskIds, taskNames, taskDescriptions, dueDates,
                    incidentIds, incidentTitles, incidentDates, provinces, towns, villages,
                    affectedPopulations, incidentDescriptions, emails, createdAts,
                    assignedUserIds, assignedUserNames);
            }
            
            }

    }
}
