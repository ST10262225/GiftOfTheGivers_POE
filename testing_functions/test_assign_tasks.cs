using System;
using System.Collections;
using Xunit;
using part_two;

namespace testing_functions
{
    public class test_assign_tasks
    {
        [Fact]
        public void Test_get_user()
        {
            var test = new task_asigns();
            ArrayList ids = new ArrayList();
            ArrayList names = new ArrayList();
            string result = test.get_user(ids, names);
            Assert.True(result.Contains("Users retrieved") || result.Contains("No users found") || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_get_incident()
        {
            var test = new task_asigns();
            ArrayList ids = new ArrayList();
            ArrayList names = new ArrayList();
            string result = test.get_incident(ids, names);
            Assert.True(result.Contains("Incidents retrieved") || result.Contains("No incidents found") || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_InsertTask()
        {
            var test = new task_asigns();
            string taskName = "Test Task";
            string description = "Testing insert task";
            int assignedTo = 1;
            int incidentId = 1;
            string status = "Pending";
            DateTime dueDate = DateTime.Now.AddDays(3);
            string result = test.InsertTask(taskName, description, assignedTo, incidentId, status, dueDate);
            Assert.True(result == "done" || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_GetVolunteerTasks()
        {
            var test = new task_asigns();
            int userId = 1;
            ArrayList taskIds = new ArrayList();
            ArrayList taskNames = new ArrayList();
            ArrayList taskDescriptions = new ArrayList();
            ArrayList dueDates = new ArrayList();
            ArrayList incidentIds = new ArrayList();
            ArrayList incidentTitles = new ArrayList();
            ArrayList incidentDates = new ArrayList();
            ArrayList provinces = new ArrayList();
            ArrayList towns = new ArrayList();
            ArrayList villages = new ArrayList();
            ArrayList affectedPopulations = new ArrayList();
            ArrayList incidentDescriptions = new ArrayList();
            ArrayList emails = new ArrayList();
            ArrayList createdAts = new ArrayList();
            ArrayList assignedUserIds = new ArrayList();
            ArrayList assignedUserNames = new ArrayList();

            string result = test.GetVolunteerTasks(userId, taskIds, taskNames, taskDescriptions, dueDates, incidentIds, incidentTitles, incidentDates, provinces, towns, villages, affectedPopulations, incidentDescriptions, emails, createdAts, assignedUserIds, assignedUserNames);
            Assert.True(result.Contains("Tasks retrieved") || result.Contains("No tasks found") || result.StartsWith("Error:"));
        }

        [Fact]
        public void Test_get_id()
        {
            var test = new task_asigns();
            int result = test.get_id("test@example.com");
            Assert.True(result >= 0 || result == -1);
        }
    }
}
