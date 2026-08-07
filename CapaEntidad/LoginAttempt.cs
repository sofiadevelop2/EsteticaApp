using System.ComponentModel.DataAnnotations;

namespace capaEntidad
{
    public class LoginAttempt
    {
        [Key] public int AttemptId { get; set; }
        public string Username { get; set; }
        public DateTime AttemptDate { get; set; } = DateTime.Now;
        public bool IsSuccessful { get; set; }
        public string IpAddress { get; set; }
    }
}