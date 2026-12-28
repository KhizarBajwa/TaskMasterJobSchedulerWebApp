using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class JobRunLog
    {
        public const int Running = 1, Completed = 2, Failed = 3;
        [Key]
        public int JobRunId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StatusId { get; set; }
        public string Server { get; set; } = "";

        public int JobSchedule_JobId { get; set; }

        public JobSchedule JobSchedule { get; set; } = null!;
    }
}
