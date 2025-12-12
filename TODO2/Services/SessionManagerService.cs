using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json;
using TODO2.Models;

namespace TODO2.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(string key,object obj , HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString("todos", chaine);
        }
        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
