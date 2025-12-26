using System;

namespace SmartTextSelector.Models
{
    public class AIConfig
    {
        public string ApiKey { get; set; }
        public string Model { get; set; } = "gpt-3.5-turbo";
        public string BaseUrl { get; set; } = "https://api.openai.com/v1/";
    }
}