using System;

namespace JobRecruitment.API.DTOs.Admin
{
    public class LockUnlockUserResponse
    {
        public Guid UserId { get; set; }
        public bool IsActive { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
