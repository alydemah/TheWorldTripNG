using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace TheWorld.Services
{
    public class DebugMailService : IMailService
    {
        // this is just for debugging, will use a real service later

        public void SendMail(string to, string from, string subject, string body)
        {
            Debug.WriteLine($"Sending Mail: To: {to}, From: {from}, Subject: {subject}, Body: {body}");

            //todo: implement real email sending
        }
    }
}
