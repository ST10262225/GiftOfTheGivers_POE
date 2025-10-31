using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;

namespace part_two.Pages
{
    public class TasksModel : PageModel
    {

        public ArrayList id = new ArrayList();
        public ArrayList name = new ArrayList();


        public ArrayList ids = new ArrayList();
        public ArrayList names = new ArrayList();


        task_asigns user = new task_asigns();
        public string message = "";
        public void OnPost()
        {

          
            // Retrieve form values using Request.Form
            string taskName = Request.Form["TaskTitle"];
            string description = Request.Form["Description"];
            DateTime startDate = Convert.ToDateTime(Request.Form["StartDate"]); 
            DateTime endDate = Convert.ToDateTime(Request.Form["EndDate"]); 
            int assignedTo = Convert.ToInt32(Request.Form["AssignedVolunteer"]); 
            int incidentId = Convert.ToInt32(Request.Form["Assignedincident"]); 

            // Call the InsertTask method
            message = user.InsertTask(taskName, description, assignedTo, incidentId, "Pending", endDate);

            user.get_incident(ids, names);
            user.get_user(id, name);
        }
        public void OnGet()
        {

            user.get_user(id,name);
            user.get_incident(ids,names);

        }
    }
}
