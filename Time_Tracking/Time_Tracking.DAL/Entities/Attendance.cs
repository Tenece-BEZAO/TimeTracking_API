namespace Time_Tracking.DAL.Entities
{
    public class Attendance : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
        public bool IsAdminOverride { get; set; }
    }

}
