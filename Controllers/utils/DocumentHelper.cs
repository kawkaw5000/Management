using Management.Models;

namespace Management
{
    public class DocumentTypeConverter
    {
        public static string ToText(DocumentTypeSchema type)
        {
            return type.ToString();
        }

    }
    public class ApprovalConverter
    {
        public static string ToText(ApprovalSchema type)
        {
            return type.ToString();
        }
    }
}
