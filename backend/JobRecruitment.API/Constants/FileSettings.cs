namespace JobRecruitment.API.Constants
{
    public static class FileSettings
    {
        public const long MaxAvatarSize  = 5 * 1024 * 1024;  // 5 MB
        public const long MaxLogoSize    = 5 * 1024 * 1024;  // 5 MB
        public const long MaxCvSize      = 10 * 1024 * 1024; // 10 MB

        public const string AvatarFolder  = "avatars";
        public const string LogoFolder     = "company-logos";
        public const string CvFolder       = "cvs";
    }
}
