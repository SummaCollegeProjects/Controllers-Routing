using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Controllers___Routing.Controllers
{
    public class KorteBroekController : Controller
    {
        // 
        // GET: /KorteBroek/
        public string Index(int ID)
        {
            if (ID == 3)
            {
                return "Welkom Stan, jij kunt ALTIJD een korte broek aan!";
            }
            else
            {
                return "Kan ik vandaag een korte broek aan?";
            }
        }
        // 
        // GET: /KorteBroek/Weer/ 
        public string Weer(int temperatuur, int regenkans)
        {
            if (temperatuur > 20 && regenkans < 50)
            {
                return "Ja, je kunt vandaag een korte broek aan!";
            }
            else
            {
                return "Nee, vandaag is geen korte broek dag.";
            }
        }
    }
}
