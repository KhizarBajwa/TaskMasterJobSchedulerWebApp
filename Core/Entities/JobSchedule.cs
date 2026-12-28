using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class JobSchedule
    {
        [Key]
        public int JobId { get; set; }
        [Required] public string JobName { get; set; } = "";
        [Required] public string JobGroup { get; set; } = "";
        public string? Description { get; set; } = "";
        public string NumberOfThreads { get; set; } = "1";

        public string? CronTriggerExpression { get; set; } = "";
        [Required] public string TriggerType { get; set; } = "";
        [Required] public string TriggerName { get; set; } = "";
        public bool IsCancelled { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
