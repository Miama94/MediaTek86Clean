using System.Collections.Generic;
using MediaTek86Clean.Models;

namespace MediaTek86Clean.DAL
{
    public class DAL
    {
        private static List<Personnel> personnels = new List<Personnel>();
        public List<Personnel> GetAllPersonnel()
        {
            return personnels;
        }
        public void AjouterPersonnel(Personnel p)
        {
            personnels.Add(p);
        }
        
    }
}