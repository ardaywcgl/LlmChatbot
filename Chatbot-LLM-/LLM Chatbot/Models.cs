using System;

namespace LLM_Chatbot
{
    public enum MessageRole
    {
        User,
        Model,
        System
    }

    public class ChatMessage
    {
        public MessageRole Role { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }

        public ChatMessage(MessageRole role, string content)
        {
            Role = role;
            Content = content;
            Timestamp = DateTime.Now;
        }

        public string GetRoleDisplayName(string modelName = "")
        {
            switch (Role)
            {
                case MessageRole.User:
                    return "🧑 Sen";
                case MessageRole.Model:
                    return string.IsNullOrEmpty(modelName) ? "🤖 Gemini" : string.Format("🤖 Gemini ({0})", modelName);
                case MessageRole.System:
                    return "⚙️ Sistem";
                default:
                    return "Bilinmeyen";
            }
        }
    }

    public class GeminiModelInfo
    {
        public string ModelId { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public class PersonaPreset
    {
        public string Name { get; set; }
        public string Instruction { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
