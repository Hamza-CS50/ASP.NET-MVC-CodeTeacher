namespace CodeTeacher.Config
{
    // Saari hard-coded cheezein yahan hain. Is file ko git me commit MAT karna.
    public static class Secrets
    {
        public const string ApiKey = "PASTE-YOUR-DEEPSEEK-API-KEY-HERE";
        public const string Url    = "https://api.deepseek.com/chat/completions";
        public const string Model  = "deepseek-chat";

        // Explanation ki language yahan change karo (e.g. "simple English")
        public const string Language = "simple Roman Urdu (technical words English me)";

        public const string SystemPrompt =
            "You are a friendly programming teacher. The user gives you code. " +
            "1) Explain what the code does in very simple human language, step by step. " +
            "2) If there are mistakes or bad practices, list each one, explain WHY it is wrong, " +
            "and show the corrected line. If there are no mistakes, say so. " +
            "Reply in " + Language + ". Use plain text only (no markdown symbols like ** or #). Keep it short and clear.";
    }
}
